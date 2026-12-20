using System.Net;
using System.Net.Http.Json;
using DTO;
using Entity.Models;
using Microsoft.Extensions.DependencyInjection;
using WebApi.Tests.Fixtures;

namespace WebApi.Tests.Integration.Api;

[Trait("Category", "Integration")]
public class CategoryApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string CategoryUrl = "/api/Category";

    private readonly CustomWebApplicationFactory factory;
    private readonly HttpClient client;

    public CategoryApiTests(CustomWebApplicationFactory factory)
    {
        this.factory = factory;
        factory.ResetAndSeed();
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_CategoriesExist_Returns200WithAllCategories()
    {
        var response = await client.GetAsync(CategoryUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var categories = await response.Content.ReadFromJsonAsync<List<CategoryDTO>>();
        Assert.Equal(["Books", "Electronics"], categories!.Select(c => c.CategoryName).Order());
    }

    [Fact]
    public async Task Get_NoCategories_Returns200WithEmptyList()
    {
        using (var scope = factory.Services.CreateScope())
        {
            TestData.Clear(scope.ServiceProvider.GetRequiredService<StoreExContext>());
        }

        var response = await client.GetAsync(CategoryUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var categories = await response.Content.ReadFromJsonAsync<List<CategoryDTO>>();
        Assert.Empty(categories!);
    }

    [Fact]
    public async Task Post_MethodNotSupported_Returns405()
    {
        var response = await client.PostAsJsonAsync(CategoryUrl, new CategoryDTO(0, "Toys"));

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }
}
