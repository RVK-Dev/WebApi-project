using Entity.Models;
using Moq;
using Repository;
using Service;

namespace WebApi.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class CategoryServiceTests
{
    private readonly Mock<ICatagoryReposetory> repository = new(MockBehavior.Strict);
    private readonly CategoryService service;

    public CategoryServiceTests()
    {
        service = new CategoryService(repository.Object);
    }

    [Fact]
    public async Task GetCategories_CategoriesExist_ReturnsCategoriesFromRepository()
    {
        var categories = new List<Category>
        {
            new() { Id = 1, CategoryName = "Electronics" },
            new() { Id = 2, CategoryName = "Books" }
        };
        repository.Setup(r => r.GetCategories()).ReturnsAsync(categories);

        var result = await service.GetCategories();

        Assert.Same(categories, result);
    }

    [Fact]
    public async Task GetCategories_NoCategories_ReturnsEmptyCollection()
    {
        repository.Setup(r => r.GetCategories()).ReturnsAsync(new List<Category>());

        var result = await service.GetCategories();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetCategories_RepositoryThrows_ExceptionPropagates()
    {
        repository.Setup(r => r.GetCategories())
            .ThrowsAsync(new InvalidOperationException("Database is down"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetCategories());
    }
}
