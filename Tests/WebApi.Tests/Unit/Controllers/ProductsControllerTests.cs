using AutoMapper;
using DTO;
using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;
using WebApi.Tests.Fixtures;

namespace WebApi.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class ProductsControllerTests : IClassFixture<MapperFixture>
{
    private readonly Mock<IProductsService> productsService = new();
    private readonly ProductsController controller;

    public ProductsControllerTests(MapperFixture mapperFixture)
    {
        IMapper mapper = mapperFixture.Mapper;
        controller = new ProductsController(productsService.Object, mapper);
    }

    private void SetupServiceToReturn(IEnumerable<Product> products)
    {
        productsService
            .Setup(s => s.GetProductsAsync(
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
            .ReturnsAsync(products);
    }

    [Fact]
    public async Task Get_ProductsFound_ReturnsOkWithMappedDtos()
    {
        var electronics = new Category { Id = 1, CategoryName = "Electronics" };
        SetupServiceToReturn(new List<Product>
        {
            new() { Id = 1, ProductName = "Laptop", Description = "Fast laptop", Price = 3000, ImageName = "laptop.png", Category = electronics }
        });

        var result = await controller.Get(null, null, null, null, []);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dtos = Assert.IsAssignableFrom<IEnumerable<ProductResDTO>>(ok.Value);
        var laptop = Assert.Single(dtos);
        Assert.Equal(new ProductResDTO(1, "Laptop", "Electronics", 3000, "Fast laptop", "laptop.png"), laptop);
    }

    [Fact]
    public async Task Get_WithFilters_PassesFiltersToService()
    {
        int?[] categoryIds = [1, 2];
        SetupServiceToReturn(new List<Product>());

        await controller.Get("lap", "fast", 100, 5000, categoryIds);

        productsService.Verify(s => s.GetProductsAsync("lap", "fast", 100, 5000, categoryIds), Times.Once);
    }

    [Fact]
    public async Task Get_NoMatches_ReturnsOkWithEmptyList()
    {
        SetupServiceToReturn(new List<Product>());

        var result = await controller.Get("does-not-exist", null, null, null, []);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dtos = Assert.IsAssignableFrom<IEnumerable<ProductResDTO>>(ok.Value);
        Assert.Empty(dtos);
    }

    [Fact]
    public async Task Get_ServiceReturnsNull_ReturnsNotFound()
    {
        SetupServiceToReturn(null!);

        var result = await controller.Get(null, null, null, null, []);

        Assert.IsType<NotFoundResult>(result.Result);
    }
}
