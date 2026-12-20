using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;

namespace WebApi.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class PasswordControllerTests
{
    private readonly Mock<IPasswordService> passwordService = new();
    private readonly PasswordController controller;

    public PasswordControllerTests()
    {
        controller = new PasswordController(passwordService.Object);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void Post_AnyPassword_ReturnsOkWithScoreFromService(int score)
    {
        passwordService.Setup(p => p.Post(It.IsAny<string>())).Returns(score);

        var result = controller.Post("any-password");

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(score, ok.Value);
    }

    [Fact]
    public void Post_AnyPassword_CallsServiceWithGivenPassword()
    {
        controller.Post("my-secret-123");

        passwordService.Verify(p => p.Post("my-secret-123"), Times.Once);
    }
}
