using AutoMapper;
using DTO;
using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Service;
using WebApi.Controllers;
using WebApi.Tests.Fixtures;

namespace WebApi.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class UsersControllerTests : IClassFixture<MapperFixture>
{
    private const int DefaultPasswordStrength = 3;

    private readonly Mock<IUserService> userService = new();
    private readonly Mock<IPasswordService> passwordService = new();
    private readonly Mock<ILogger<UsersController>> logger = new();
    private readonly IMapper mapper;
    private readonly UsersController controller;

    private readonly User sara = new() { Id = 5, Name = "Sara", LastName = "Cohen", Email = "sara@test.com", Password = TestData.StrongPassword };
    private readonly UserReqDTO newUserRequest = new(TestData.StrongPassword, "Sara", "Cohen", "sara@test.com");
    private readonly UserLoginDTO loginRequest = new("sara@test.com", TestData.StrongPassword);

    public UsersControllerTests(MapperFixture mapperFixture)
    {
        mapper = mapperFixture.Mapper;
        controller = CreateController(DefaultPasswordStrength);
    }

    private UsersController CreateController(int passwordStrength)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PasswordStrong"] = passwordStrength.ToString()
            })
            .Build();

        return new UsersController(userService.Object, passwordService.Object, configuration, logger.Object, mapper);
    }

    [Fact]
    public async Task Get_UserExists_ReturnsOkWithUserDto()
    {
        userService.Setup(s => s.GetUserById(5)).ReturnsAsync(sara);

        var result = await controller.Get(5);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<UserResDTO>(ok.Value);
        Assert.Equal(new UserResDTO(5, "Sara", "Cohen", "sara@test.com"), dto);
    }

    [Fact]
    public async Task Get_UserDoesNotExist_ReturnsNotFound()
    {
        userService.Setup(s => s.GetUserById(999)).ReturnsAsync((User)null!);

        var result = await controller.Get(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Theory]
    [InlineData(2, typeof(BadRequestResult))]
    [InlineData(3, typeof(CreatedAtActionResult))]
    [InlineData(4, typeof(CreatedAtActionResult))]
    public async Task Post_PasswordScore_ReturnsExpectedResult(int score, Type expectedResultType)
    {
        passwordService.Setup(p => p.Post(It.IsAny<string>())).Returns(score);

        var result = await controller.Post(newUserRequest);

        Assert.IsType(expectedResultType, result.Result);
    }

    [Fact]
    public async Task Post_StrongPassword_ReturnsCreatedAtGetWithNewId()
    {
        passwordService.Setup(p => p.Post(It.IsAny<string>())).Returns(4);
        userService.Setup(s => s.Post(It.IsAny<User>()))
            .Callback<User>(user => user.Id = 7)
            .ReturnsAsync((User user) => user);

        var result = await controller.Post(newUserRequest);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(UsersController.Get), created.ActionName);
        Assert.Equal(7, created.RouteValues!["id"]);
    }

    [Fact]
    public async Task Post_WeakPassword_NeverSavesUser()
    {
        passwordService.Setup(p => p.Post(It.IsAny<string>())).Returns(1);

        await controller.Post(newUserRequest);

        userService.Verify(s => s.Post(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Post_StrongPassword_ResponseDoesNotExposePassword()
    {
        passwordService.Setup(p => p.Post(It.IsAny<string>())).Returns(4);

        var result = await controller.Post(newUserRequest);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.IsType<UserResDTO>(created.Value);
    }

    [Fact]
    public async Task Post_AnyUser_NeverLogsPassword()
    {
        passwordService.Setup(p => p.Post(It.IsAny<string>())).Returns(4);

        await controller.Post(newUserRequest);

        logger.Verify(l => l.Log(
                It.IsAny<LogLevel>(),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((state, _) => state.ToString()!.Contains(TestData.StrongPassword)),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Never);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithUser()
    {
        userService.Setup(s => s.Post(loginRequest)).ReturnsAsync(sara);

        var result = await controller.Post(loginRequest);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<UserResDTO>(ok.Value);
        Assert.Equal(sara.Id, dto.Id);
    }

    [Fact]
    public async Task Login_InvalidCredentials_ReturnsUnauthorized()
    {
        userService.Setup(s => s.Post(It.IsAny<UserLoginDTO>())).ReturnsAsync((User)null!);

        var result = await controller.Post(new UserLoginDTO("sara@test.com", "wrong-password"));

        Assert.IsType<UnauthorizedResult>(result.Result);
    }

    [Fact]
    public async Task Put_StrongPassword_ReturnsOk()
    {
        passwordService.Setup(p => p.Post(It.IsAny<string>())).Returns(4);

        var result = await controller.Put(5, newUserRequest);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task Put_StrongPassword_UpdatesUserWithGivenId()
    {
        passwordService.Setup(p => p.Post(It.IsAny<string>())).Returns(4);

        await controller.Put(5, newUserRequest);

        userService.Verify(s => s.Put(5, It.Is<User>(u => u.Email == "sara@test.com")), Times.Once);
    }

    [Fact]
    public async Task Put_WeakPassword_ReturnsBadRequest()
    {
        passwordService.Setup(p => p.Post(It.IsAny<string>())).Returns(1);

        var result = await controller.Put(5, newUserRequest);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task Put_PasswordBelowConfiguredStrength_ReturnsBadRequest()
    {
        var strictController = CreateController(passwordStrength: 4);
        passwordService.Setup(p => p.Post(It.IsAny<string>())).Returns(3);

        var result = await strictController.Put(5, newUserRequest);

        Assert.IsType<BadRequestResult>(result);
    }
}
