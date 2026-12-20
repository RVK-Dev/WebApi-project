using System.Net;
using System.Net.Http.Json;
using DTO;
using WebApi.Tests.Fixtures;

namespace WebApi.Tests.Integration.Api;

[Trait("Category", "Integration")]
public class ProductsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string ProductsUrl = "/api/Products";

    private readonly HttpClient client;
    private readonly SeededData seeded;

    public ProductsApiTests(CustomWebApplicationFactory factory)
    {
        seeded = factory.ResetAndSeed();
        client = factory.CreateClient();
    }

    private async Task<string[]> GetProductNamesAsync(string query)
    {
        var products = await client.GetFromJsonAsync<List<ProductResDTO>>($"{ProductsUrl}{query}");
        return products!.Select(product => product.ProductName).ToArray();
    }

    [Fact]
    public async Task Get_NoFilters_Returns200WithAllProductsSortedByPrice()
    {
        var response = await client.GetAsync(ProductsUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["Novel", "Phone", "Laptop"], await GetProductNamesAsync(""));
    }

    [Fact]
    public async Task Get_ByName_ReturnsMatchingProducts()
    {
        var names = await GetProductNamesAsync("?name=Lap");

        Assert.Equal(["Laptop"], names);
    }

    [Fact]
    public async Task Get_ByPriceRange_ReturnsProductsInRange()
    {
        var names = await GetProductNamesAsync("?minPrice=100&maxPrice=2000");

        Assert.Equal(["Phone"], names);
    }

    [Fact]
    public async Task Get_ByTwoCategoriesInQueryString_ReturnsProductsOfBoth()
    {
        var names = await GetProductNamesAsync($"?categoryIds={seeded.Books.Id}&categoryIds={seeded.Electronics.Id}");

        Assert.Equal(["Novel", "Phone", "Laptop"], names);
    }

    [Fact]
    public async Task Get_NoMatches_Returns200WithEmptyList()
    {
        var response = await client.GetAsync($"{ProductsUrl}?name=Television");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = await response.Content.ReadFromJsonAsync<List<ProductResDTO>>();
        Assert.Empty(products!);
    }

    [Fact]
    public async Task Get_PriceIsNotANumber_Returns400()
    {
        var response = await client.GetAsync($"{ProductsUrl}?minPrice=abc");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_AnyProduct_ResponseIncludesCategoryName()
    {
        var products = await client.GetFromJsonAsync<List<ProductResDTO>>(ProductsUrl);

        var laptop = Assert.Single(products!, product => product.ProductName == "Laptop");
        Assert.Equal("Electronics", laptop.CategoryName);
    }
}
