using DomCoreERP.Core.Exception;
using DomCoreERP.Core.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using Npgsql;

namespace DomCoreERP.Service;

public class RetryService : IRetryService
{
    private readonly ILogger<RetryService> _logger;

    public RetryService(ILogger<RetryService> logger) => _logger = logger;

    public async Task<T> ExecuteOnConflictAsync<T>(
        Func<Task<T>> operation,
        int maxAttempts = 5,
        int baseDelayMs = 50,
        Func<Exception, bool>? additionalRetryCondition = null)
    {
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (Exception ex) when (ShouldRetry(ex, additionalRetryCondition) && attempt < maxAttempts)
            {
                int exponentialCeiling = baseDelayMs * ((1 << Math.Min(attempt, 10)) - 1);
                int cappedCeiling = Math.Min(exponentialCeiling, 5000);
                int delay = Random.Shared.Next(baseDelayMs / 2, cappedCeiling + 1);

                _logger.LogWarning(
                    ex,
                    "Database conflict on attempt {Attempt}/{MaxAttempts}. Retrying in {DelayMs}ms.",
                    attempt, maxAttempts, delay);

                await Task.Delay(delay);
            }
            catch (Exception ex) when (ShouldRetry(ex, additionalRetryCondition))
            {
                _logger.LogError(
                    ex,
                    "Database conflict persisted after {MaxAttempts} attempts. Giving up.",
                    maxAttempts);

                throw new ApiException(
                    "The system is busy. Please try again in a moment.", 503);
            }
        }

        throw new InvalidOperationException("unreachable");
    }
    
    private static bool IsWhitelistedUniqueRace(PostgresException pg)
    {
        if (pg.SqlState != PostgresErrorCodes.UniqueViolation) // "23505"
            return false;

        return pg.ConstraintName is "IX_Invoices_InvoiceNumber"; // add only race-prone unique constraints
    }
    private const string InvoiceNumberUniqueIndex = "IX_Invoices_CompanyId_InvoiceNumber";
    /// <summary>
    /// Override in derived classes to add custom retryable exception types (e.g., deadlocks, timeouts).
    /// </summary>
    protected virtual bool IsTransientConflict(Exception ex)
    {
        // 1. Optimistic concurrency conflict (RowVersion mismatch)
        if (ex is DbUpdateConcurrencyException)
            return true;

        // 2. Unique constraint / duplicate key violation
        if (ex is DbUpdateException { InnerException: PostgresException pg }
            && pg.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return string.Equals(pg.ConstraintName, InvoiceNumberUniqueIndex, StringComparison.Ordinal);
        }

        return false;
    }

    private bool ShouldRetry(Exception ex, Func<Exception, bool>? additionalCondition)
    {
        return IsTransientConflict(ex) || (additionalCondition?.Invoke(ex) ?? false);
    }
}