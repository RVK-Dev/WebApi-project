using System.Net;
using System.Net.Http.Json;
using DTO;
using WebApi.Tests.Fixtures;

namespace WebApi.Tests.Integration.Api;

[Trait("Category", "Integration")]
public class UsersApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string UsersUrl = "/api/Users";

    private readonly HttpClient client;
    private readonly SeededData seeded;

    public UsersApiTests(CustomWebApplicationFactory factory)
    {
        seeded = factory.ResetAndSeed();
        client = factory.CreateClient();
    }

    private static UserReqDTO NewUserRequest(string password = TestData.StrongPassword, string email = "dina@test.com") =>
        new(password, "Dina", "Levi", email);

    [Fact]
    public async Task Register_StrongPassword_Returns201WithLocationOfNewUser()
    {
        var response = await client.PostAsJsonAsync(UsersUrl, NewUserRequest());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<UserResDTO>();
        Assert.EndsWith($"{UsersUrl}/{created!.Id}", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Register_WeakPassword_Returns400()
    {
        var response = await client.PostAsJsonAsync(UsersUrl, NewUserRequest(password: TestData.WeakPassword));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_InvalidEmail_Returns400()
    {
        var response = await client.PostAsJsonAsync(UsersUrl, NewUserRequest(email: "not-an-email"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_MissingName_Returns400()
    {
        var bodyWithoutName = new { password = TestData.StrongPassword, lastName = "Levi", email = "dina@test.com" };

        var response = await client.PostAsJsonAsync(UsersUrl, bodyWithoutName);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_StrongPassword_ResponseBodyDoesNotContainPassword()
    {
        var response = await client.PostAsJsonAsync(UsersUrl, NewUserRequest());

        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(TestData.StrongPassword, body);
    }

    [Fact]
    public async Task GetById_UserExists_Returns200WithUser()
    {
        var response = await client.GetAsync($"{UsersUrl}/{seeded.Sara.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<UserResDTO>();
        Assert.Equal("sara@test.com", user!.Email);
    }

    [Fact]
    public async Task GetById_UserDoesNotExist_Returns404()
    {
        var response = await client.GetAsync($"{UsersUrl}/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Login_CorrectCredentials_Returns200WithUser()
    {
        var response = await client.PostAsJsonAsync($"{UsersUrl}/login", new UserLoginDTO("sara@test.com", TestData.StrongPassword));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<UserResDTO>();
        Assert.Equal(seeded.Sara.Id, user!.Id);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var response = await client.PostAsJsonAsync($"{UsersUrl}/login", new UserLoginDTO("sara@test.com", "wrong-password"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Update_StrongPassword_Returns200AndSavesChanges()
    {
        var update = NewUserRequest(email: "sara.new@test.com");

        var response = await client.PutAsJsonAsync($"{UsersUrl}/{seeded.Sara.Id}", update);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await client.GetFromJsonAsync<UserResDTO>($"{UsersUrl}/{seeded.Sara.Id}");
        Assert.Equal("sara.new@test.com", user!.Email);
    }

    [Fact]
    public async Task Update_WeakPassword_Returns400()
    {
        var response = await client.PutAsJsonAsync($"{UsersUrl}/{seeded.Sara.Id}", NewUserRequest(password: TestData.WeakPassword));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task RegisterThenLoginThenGet_FullFlow_ReturnsSameUser()
    {
        var registerResponse = await client.PostAsJsonAsync(UsersUrl, NewUserRequest());
        var loginResponse = await client.PostAsJsonAsync($"{UsersUrl}/login", new UserLoginDTO("dina@test.com", TestData.StrongPassword));
        var loggedIn = await loginResponse.Content.ReadFromJsonAsync<UserResDTO>();

        var fromLocation = await client.GetFromJsonAsync<UserResDTO>(registerResponse.Headers.Location);

        Assert.Equal(loggedIn, fromLocation);
    }
}
