using System.Net.Http.Json;
using DomCoreERP.Core.DTOS.Customers;
using DomCoreERP.Core.DTOS.Invoices;
using DomCoreERP.Core.DTOS.Products;
using DomCoreERP.Core.Pagination;
using DomCoreERP.Tests.Fixture;
using DomCoreERP.Tests.Helpers;
using FluentAssertions;

namespace DomCoreERP.Tests.BusinessLogic;

[Collection("TestApi")]
public class SearchCaseInsensitivityTests
{
    private readonly TestWebApplicationFactory _factory;

    public SearchCaseInsensitivityTests(TestWebApplicationFactory factory) => _factory = factory;

    private async Task<HttpClient> AdminAClientAsync()
    {
        var client = _factory.CreateClient();
        var token = await TestAuth.LoginAsync(client, TestConstants.AdminAEmail, TestConstants.DemoPassword);
        return client.WithToken(token);
    }

    [Fact]
    public async Task Products_Search_IsCaseInsensitive()
    {
        var client = await AdminAClientAsync();
        var name = $"Zeta Widget {Guid.NewGuid():N}";

        var createRes = await client.PostAsJsonAsync("/api/products", new
        {
            name,
            sku = $"CI-{Guid.NewGuid():N}",
            sellingPrice = 15m,
            minimumStock = 1m,
        });
        createRes.EnsureSuccessStatusCode();

        foreach (var term in new[] { "zeta widget", "ZETA WIDGET", "Zeta Widget" })
        {
            var page = await client.GetFromJsonAsync<PagedResult<ProductListItemDto>>(
                $"/api/products?search={Uri.EscapeDataString(term)}&pageSize=100", TestAuth.JsonOptions);

            page!.Items.Should().Contain(p => p.Name == name,
                $"search '{term}' must match case-insensitively");
        }
    }

    [Fact]
    public async Task Customers_Search_IsCaseInsensitive()
    {
        var client = await AdminAClientAsync();
        var name = $"Omega Customer {Guid.NewGuid():N}";

        var createRes = await client.PostAsJsonAsync("/api/customers", new
{
    name,
    phone = $"010{(DateTime.UtcNow.Ticks % 100000000):D8}", // 11 numeric chars, ≤ maxLength 30
});
if (!createRes.IsSuccessStatusCode)
{
    var body = await createRes.Content.ReadAsStringAsync();
    throw new InvalidOperationException(
        $"Customer creation failed: {(int)createRes.StatusCode} - {body}");
}

        var page = await client.GetFromJsonAsync<PagedResult<CustomerListItemDto>>(
            $"/api/customers?search={Uri.EscapeDataString("omega customer")}&pageSize=100", TestAuth.JsonOptions);

        page!.Items.Should().Contain(c => c.Name == name);
    }

    [Fact]
    public async Task Invoices_Search_ByInvoiceNumber_IsCaseInsensitive()
    {
        var client = await AdminAClientAsync();

        var products = await client.GetFromJsonAsync<PagedResult<ProductListItemDto>>(
            "/api/products?pageSize=100", TestAuth.JsonOptions);
        var customers = await client.GetFromJsonAsync<PagedResult<CustomerListItemDto>>(
            "/api/customers?pageSize=100", TestAuth.JsonOptions);

        var draftRes = await client.PostAsJsonAsync("/api/invoices", new
        {
            customerId = customers!.Items[0].Id,
            items = new[] { new { productId = products!.Items[0].Id, quantity = 1m } },
            discount = 0m,
            tax = 0m,
        });
        draftRes.EnsureSuccessStatusCode();
        var draft = await draftRes.Content.ReadFromJsonAsync<InvoiceDetailDto>(TestAuth.JsonOptions);

        var byNumber = await client.GetFromJsonAsync<PagedResult<InvoiceListItemDto>>(
            $"/api/invoices?search={Uri.EscapeDataString(draft!.InvoiceNumber.ToLowerInvariant())}&pageSize=100",
            TestAuth.JsonOptions);

        byNumber!.Items.Should().Contain(i => i.Id == draft.Id);
    }
}
