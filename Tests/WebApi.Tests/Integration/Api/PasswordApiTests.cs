using System.Net;
using System.Net.Http.Json;
using WebApi.Tests.Fixtures;

namespace WebApi.Tests.Integration.Api;

[Trait("Category", "Integration")]
public class PasswordApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string PasswordUrl = "/api/Password";
    private const int MinimumStrongScore = 3;

    private readonly HttpClient client;

    public PasswordApiTests(CustomWebApplicationFactory factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_StrongPassword_Returns200WithHighScore()
    {
        var response = await client.PostAsJsonAsync(PasswordUrl, TestData.StrongPassword);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var score = await response.Content.ReadFromJsonAsync<int>();
        Assert.True(score >= MinimumStrongScore, $"Expected a strong score, got {score}.");
    }

    [Fact]
    public async Task Post_WeakPassword_Returns200WithLowScore()
    {
        var response = await client.PostAsJsonAsync(PasswordUrl, TestData.WeakPassword);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var score = await response.Content.ReadFromJsonAsync<int>();
        Assert.True(score < MinimumStrongScore, $"Expected a weak score, got {score}.");
    }

    [Fact]
    public async Task Post_EmptyPassword_Returns200WithScoreZero()
    {
        var response = await client.PostAsJsonAsync(PasswordUrl, string.Empty);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, await response.Content.ReadFromJsonAsync<int>());
    }

    [Fact]
    public async Task Post_NoBody_Returns415()
    {
        var response = await client.PostAsync(PasswordUrl, content: null);

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Fact]
    public async Task Get_MethodNotSupported_Returns405()
    {
        var response = await client.GetAsync(PasswordUrl);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }
}
