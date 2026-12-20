using DTO;
using Entity.Models;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.Fixtures;

namespace WebApi.Tests.Integration.Repositories;

[Trait("Category", "Integration")]
public class UserRepositoryTests : IClassFixture<SqliteDbFixture>, IDisposable
{
    private readonly SqliteDbFixture fixture;
    private readonly StoreExContext db;
    private readonly UserRepository repository;
    private readonly SeededData seeded;

    public UserRepositoryTests(SqliteDbFixture fixture)
    {
        this.fixture = fixture;
        seeded = fixture.ResetAndSeed();
        db = fixture.CreateContext();
        repository = new UserRepository(db);
    }

    public void Dispose() => db.Dispose();

    private static User NewUser(string email) =>
        new() { Name = "Dina", LastName = "Levi", Email = email, Password = TestData.StrongPassword };

    [Fact]
    public async Task GetUserById_UserExists_ReturnsUser()
    {
        var user = await repository.GetUserById(seeded.Sara.Id);

        Assert.Equal("sara@test.com", user.Email);
    }

    [Fact]
    public async Task GetUserById_UserDoesNotExist_ReturnsNull()
    {
        var user = await repository.GetUserById(99999);

        Assert.Null(user);
    }

    [Fact]
    public async Task Post_NewUser_SavesUserToDatabase()
    {
        var saved = await repository.Post(NewUser("dina@test.com"));

        using var freshDb = fixture.CreateContext();
        var fromDatabase = await freshDb.Users.SingleAsync(u => u.Id == saved.Id);
        Assert.Equal("dina@test.com", fromDatabase.Email);
    }

    [Fact]
    public async Task Post_NewUser_AssignsNewId()
    {
        var saved = await repository.Post(NewUser("dina@test.com"));

        Assert.True(saved.Id > 0);
    }

    [Fact]
    public async Task Post_EmailAlreadyExists_DoesNotCreateSecondUser()
    {
        await Record.ExceptionAsync(() => repository.Post(NewUser("sara@test.com")));

        using var freshDb = fixture.CreateContext();
        Assert.Equal(1, await freshDb.Users.CountAsync(u => u.Email == "sara@test.com"));
    }

    [Fact]
    public async Task Login_CorrectEmailAndPassword_ReturnsUser()
    {
        var user = await repository.Post(new UserLoginDTO("sara@test.com", TestData.StrongPassword));

        Assert.Equal(seeded.Sara.Id, user.Id);
    }

    [Theory]
    [InlineData("sara@test.com", "wrong-password")]
    [InlineData("nobody@test.com", TestData.StrongPassword)]
    [InlineData("sara@test.com", "GX7#PLQ!92VZ")]
    public async Task Login_WrongEmailOrPassword_ReturnsNull(string email, string password)
    {
        var user = await repository.Post(new UserLoginDTO(email, password));

        Assert.Null(user);
    }

    [Fact]
    public async Task Put_ExistingUser_SavesChangesToDatabase()
    {
        var update = new User { Name = "Sara", LastName = "Levi", Email = "sara.levi@test.com", Password = TestData.StrongPassword };

        await repository.Put(seeded.Sara.Id, update);

        using var freshDb = fixture.CreateContext();
        var fromDatabase = await freshDb.Users.SingleAsync(u => u.Id == seeded.Sara.Id);
        Assert.Equal("sara.levi@test.com", fromDatabase.Email);
    }

    [Fact]
    public async Task Put_UserDoesNotExist_ThrowsConcurrencyException()
    {
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => repository.Put(99999, NewUser("ghost@test.com")));
    }
}
