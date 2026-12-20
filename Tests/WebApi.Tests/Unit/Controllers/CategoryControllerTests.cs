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
public class CategoryControllerTests : IClassFixture<MapperFixture>
{
    private readonly Mock<ICategoryService> categoryService = new();
    private readonly CategoryController controller;

    public CategoryControllerTests(MapperFixture mapperFixture)
    {
        IMapper mapper = mapperFixture.Mapper;
        controller = new CategoryController(categoryService.Object, mapper);
    }

    [Fact]
    public async Task Get_CategoriesExist_ReturnsOkWithDtos()
    {
        categoryService.Setup(s => s.GetCategories()).ReturnsAsync(new List<Category>
        {
            new() { Id = 1, CategoryName = "Electronics" },
            new() { Id = 2, CategoryName = "Books" }
        });

        var result = await controller.Get();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dtos = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value);
        Assert.Equal(
            [new CategoryDTO(1, "Electronics"), new CategoryDTO(2, "Books")],
            dtos);
    }

    [Fact]
    public async Task Get_ServiceReturnsNull_ReturnsNotFound()
    {
        categoryService.Setup(s => s.GetCategories()).ReturnsAsync((IEnumerable<Category>)null!);

        var result = await controller.Get();

        Assert.IsType<NotFoundResult>(result.Result);
    }
}
