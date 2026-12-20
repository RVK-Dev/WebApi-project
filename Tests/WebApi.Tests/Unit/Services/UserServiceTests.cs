using DTO;
using Entity.Models;
using Moq;
using Repository;
using Service;

namespace WebApi.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class UserServiceTests
{
    private readonly Mock<IUserRepository> repository = new(MockBehavior.Strict);
    private readonly UserService service;

    private readonly User sara = new() { Id = 5, Name = "Sara", LastName = "Cohen", Email = "sara@test.com", Password = "Gx7#pLq!92vZ" };

    public UserServiceTests()
    {
        service = new UserService(repository.Object);
    }

    [Fact]
    public async Task GetUserById_UserExists_ReturnsUserFromRepository()
    {
        repository.Setup(r => r.GetUserById(5)).ReturnsAsync(sara);

        var result = await service.GetUserById(5);

        Assert.Same(sara, result);
    }

    [Fact]
    public async Task GetUserById_UserDoesNotExist_ReturnsNull()
    {
        repository.Setup(r => r.GetUserById(999)).ReturnsAsync((User)null!);

        var result = await service.GetUserById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task Post_NewUser_ReturnsUserSavedByRepository()
    {
        repository.Setup(r => r.Post(sara)).ReturnsAsync(sara);

        var result = await service.Post(sara);

        Assert.Same(sara, result);
    }

    [Fact]
    public async Task Post_RepositoryThrows_ExceptionPropagates()
    {
        repository.Setup(r => r.Post(It.IsAny<User>()))
            .ThrowsAsync(new InvalidOperationException("Duplicate email"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.Post(sara));
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsMatchingUser()
    {
        var login = new UserLoginDTO("sara@test.com", "Gx7#pLq!92vZ");
        repository.Setup(r => r.Post(login)).ReturnsAsync(sara);

        var result = await service.Post(login);

        Assert.Same(sara, result);
    }

    [Fact]
    public async Task Login_InvalidCredentials_ReturnsNull()
    {
        var login = new UserLoginDTO("sara@test.com", "wrong-password");
        repository.Setup(r => r.Post(login)).ReturnsAsync((User)null!);

        var result = await service.Post(login);

        Assert.Null(result);
    }

    [Fact]
    public async Task Put_AnyUser_PassesSameIdAndUserToRepository()
    {
        repository.Setup(r => r.Put(5, sara)).Returns(Task.CompletedTask);

        await service.Put(5, sara);

        repository.Verify(r => r.Put(5, sara), Times.Once);
    }
}
