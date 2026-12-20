using Entity.Models;
using Moq;
using Repository;
using Service;

namespace WebApi.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class ProductsServiceTests
{
    private readonly Mock<IProductsReposetory> repository = new(MockBehavior.Strict);
    private readonly ProductsService service;

    public ProductsServiceTests()
    {
        service = new ProductsService(repository.Object);
    }

    [Fact]
    public async Task GetProductsAsync_ProductsFound_ReturnsProductsFromRepository()
    {
        var products = new List<Product>
        {
            new() { Id = 1, ProductName = "Laptop", Price = 3000 },
            new() { Id = 2, ProductName = "Phone", Price = 1500 }
        };
        repository.Setup(r => r.GetProductsAsync(null, null, null, null, It.IsAny<int?[]>()))
            .ReturnsAsync(products);

        var result = await service.GetProductsAsync(null, null, null, null, []);

        Assert.Same(products, result);
    }

    [Fact]
    public async Task GetProductsAsync_WithFilters_PassesSameFiltersToRepository()
    {
        int?[] categoryIds = [1, 2];
        repository.Setup(r => r.GetProductsAsync("lap", "fast", 100, 5000, categoryIds))
            .ReturnsAsync(new List<Product>());

        await service.GetProductsAsync("lap", "fast", 100, 5000, categoryIds);

        repository.Verify(r => r.GetProductsAsync("lap", "fast", 100, 5000, categoryIds), Times.Once);
    }

    [Fact]
    public async Task GetProductsAsync_NoMatches_ReturnsEmptyCollection()
    {
        repository.Setup(r => r.GetProductsAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
            .ReturnsAsync(new List<Product>());

        var result = await service.GetProductsAsync("does-not-exist", null, null, null, []);

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetProductsAsync_RepositoryThrows_ExceptionPropagates()
    {
        repository.Setup(r => r.GetProductsAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
            .ThrowsAsync(new TimeoutException("Database timeout"));

        await Assert.ThrowsAsync<TimeoutException>(() => service.GetProductsAsync(null, null, null, null, []));
    }
}
