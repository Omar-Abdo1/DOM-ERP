using DomCoreERP.Repository;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace DomCoreERP.Tests.Fixture;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"domcore_test_{Guid.NewGuid():N}";

    private readonly string _host =
        Environment.GetEnvironmentVariable("DOMCORETEST_PG_HOST") ?? "localhost";

    private readonly string _port =
        Environment.GetEnvironmentVariable("DOMCORETEST_PG_PORT") ?? "5432";

    private readonly string _user =
        Environment.GetEnvironmentVariable("DOMCORETEST_PG_USER") ?? "postgres";

    private readonly string _password =
        Environment.GetEnvironmentVariable("DOMCORETEST_PG_PASSWORD") ?? "DomCore!123";

    private string AdminConnectionString =>
        $"Host={_host};Port={_port};Database=postgres;Username={_user};Password={_password}";

    private string TestConnectionString =>
        $"Host={_host};Port={_port};Database={_dbName};Username={_user};Password={_password}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d =>
                d.ServiceType == typeof(DbContextOptions<DomCoreContext>));
            if (descriptor is not null) services.Remove(descriptor);

            services.AddDbContext<DomCoreContext>(options =>
                options.UseNpgsql(TestConnectionString),
                ServiceLifetime.Scoped);
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            try
            {
                using var conn = new NpgsqlConnection(AdminConnectionString);
                conn.Open();

                using var terminateCmd = conn.CreateCommand();
                terminateCmd.CommandText = @"
                    SELECT pg_terminate_backend(pid)
                    FROM pg_stat_activity
                    WHERE datname = @dbName
                      AND pid <> pg_backend_pid();";
                terminateCmd.Parameters.AddWithValue("dbName", _dbName);
                terminateCmd.ExecuteNonQuery();

                using var dropCmd = conn.CreateCommand();
                dropCmd.CommandText = $"DROP DATABASE IF EXISTS \"{_dbName}\";";
                dropCmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(
                    $"[TEST CLEANUP FAILED] Could not drop test DB '{_dbName}': {ex.Message}\n" +
                    $"Drop manually: DROP DATABASE IF EXISTS \"{_dbName}\";");
            }
        }

        base.Dispose(disposing);
    }
}

[CollectionDefinition("TestApi")]
public class TestApiCollection : ICollectionFixture<TestWebApplicationFactory> { }