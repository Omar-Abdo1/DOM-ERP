using System.Net.Http.Json;
using DomCoreERP.Core.DTOS.Products;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Repository;
using DomCoreERP.Tests.Fixture;
using DomCoreERP.Tests.Helpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DomCoreERP.Tests.Concurrency;

[Collection("TestApi")]
public class XminConcurrencyTests
{
    private readonly TestWebApplicationFactory _factory;

    public XminConcurrencyTests(TestWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task TwoIndependentContexts_LoadingSameProductBeforeEitherSaves_OneSucceedsOneThrows()
    {
        // Create the product through the API so all required fields + xmin are set by the normal path.
        var adminClient = _factory.CreateClient();
        var token = await TestAuth.LoginAsync(adminClient, TestConstants.AdminAEmail, TestConstants.DemoPassword);
        adminClient.WithToken(token);

        var createRes = await adminClient.PostAsJsonAsync("/api/products", new
        {
            name = $"xmin-concurrency-{Guid.NewGuid():N}",
            sku = $"XMIN-{Guid.NewGuid():N}",
            sellingPrice = 10m,
            minimumStock = 0m,
        });
        createRes.EnsureSuccessStatusCode();
        var created = await createRes.Content.ReadFromJsonAsync<ProductDetailDto>(TestAuth.JsonOptions);
        var productId = created!.Id;

        using var scope1 = _factory.Services.CreateScope();
        using var scope2 = _factory.Services.CreateScope();
        var ctx1 = scope1.ServiceProvider.GetRequiredService<DomCoreContext>();
        var ctx2 = scope2.ServiceProvider.GetRequiredService<DomCoreContext>();

        // Both contexts load the SAME row before either saves (default ReadCommitted).
        var p1 = await ctx1.Set<Product>().IgnoreQueryFilters().SingleAsync(p => p.Id == productId);
        var p2 = await ctx2.Set<Product>().IgnoreQueryFilters().SingleAsync(p => p.Id == productId);

        p1.Name = "updated-by-context-1";
        p2.Name = "updated-by-context-2";

        var save1 = ctx1.SaveChangesAsync();
        var save2 = ctx2.SaveChangesAsync();

        var failures = new List<Exception>();
        async Task Observe(Task t)
        {
            try { await t; }
            catch (Exception ex) { lock (failures) failures.Add(ex); }
        }
        await Task.WhenAll(Observe(save1), Observe(save2));

        failures.Should().ContainSingle();
        failures[0].Should().BeOfType<DbUpdateConcurrencyException>(
            "the second UPDATE must include the stale xmin and affect 0 rows");
    }
}
