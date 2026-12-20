using Entity.Models;
using Repository;
using WebApi.Tests.Fixtures;

namespace WebApi.Tests.Integration.Repositories;

[Trait("Category", "Integration")]
public class ProductsRepositoryTests : IClassFixture<SqliteDbFixture>, IDisposable
{
    private readonly StoreExContext db;
    private readonly ProductsReposetory repository;
    private readonly SeededData seeded;

    public ProductsRepositoryTests(SqliteDbFixture fixture)
    {
        seeded = fixture.ResetAndSeed();
        db = fixture.CreateContext();
        repository = new ProductsReposetory(db);
    }

    public void Dispose() => db.Dispose();

    private static string[] NamesOf(IEnumerable<Product> products) =>
        products.Select(product => product.ProductName).ToArray();

    [Fact]
    public async Task GetProductsAsync_NoFilters_ReturnsAllProductsSortedByPrice()
    {
        var products = await repository.GetProductsAsync(null, null, null, null, []);

        Assert.Equal(["Novel", "Phone", "Laptop"], NamesOf(products));
    }

    [Theory]
    [InlineData("Lap", new[] { "Laptop" })]
    [InlineData("Pho", new[] { "Phone" })]
    public async Task GetProductsAsync_ByName_ReturnsOnlyMatchingProducts(string name, string[] expected)
    {
        var products = await repository.GetProductsAsync(name, null, null, null, []);

        Assert.Equal(expected, NamesOf(products));
    }

    [Fact]
    public async Task GetProductsAsync_ByDescription_ReturnsOnlyMatchingProducts()
    {
        var products = await repository.GetProductsAsync(null, "book", null, null, []);

        Assert.Equal(["Novel"], NamesOf(products));
    }

    [Theory]
    [InlineData(100, 2000, new[] { "Phone" })]
    [InlineData(null, 100, new[] { "Novel" })]
    [InlineData(1500, null, new[] { "Phone", "Laptop" })]
    [InlineData(50, 50, new[] { "Novel" })]
    public async Task GetProductsAsync_ByPriceRange_ReturnsProductsInsideRangeInclusive(int? minPrice, int? maxPrice, string[] expected)
    {
        var products = await repository.GetProductsAsync(null, null, minPrice, maxPrice, []);

        Assert.Equal(expected, NamesOf(products));
    }

    [Fact]
    public async Task GetProductsAsync_ByOneCategory_ReturnsOnlyProductsOfThatCategory()
    {
        var products = await repository.GetProductsAsync(null, null, null, null, [seeded.Books.Id]);

        Assert.Equal(["Novel"], NamesOf(products));
    }

    [Fact]
    public async Task GetProductsAsync_ByTwoCategories_ReturnsProductsOfBoth()
    {
        var products = await repository.GetProductsAsync(null, null, null, null, [seeded.Books.Id, seeded.Electronics.Id]);

        Assert.Equal(["Novel", "Phone", "Laptop"], NamesOf(products));
    }

    [Fact]
    public async Task GetProductsAsync_CombinedFilters_ReturnsProductsMatchingAll()
    {
        var products = await repository.GetProductsAsync(null, null, null, 2000, [seeded.Electronics.Id]);

        Assert.Equal(["Phone"], NamesOf(products));
    }

    [Fact]
    public async Task GetProductsAsync_NameDoesNotExist_ReturnsEmpty()
    {
        var products = await repository.GetProductsAsync("Television", null, null, null, []);

        Assert.Empty(products);
    }

    [Fact]
    public async Task GetProductsAsync_MinPriceGreaterThanMaxPrice_ReturnsEmpty()
    {
        var products = await repository.GetProductsAsync(null, null, 2000, 100, []);

        Assert.Empty(products);
    }

    [Fact]
    public async Task GetProductsAsync_CategoryDoesNotExist_ReturnsEmpty()
    {
        var products = await repository.GetProductsAsync(null, null, null, null, [99999]);

        Assert.Empty(products);
    }

    [Fact]
    public async Task GetProductsAsync_AnyProduct_LoadsItsCategory()
    {
        var products = await repository.GetProductsAsync(null, null, null, null, []);

        Assert.All(products, product => Assert.NotNull(product.Category));
    }
}
