using Service;

namespace WebApi.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class PasswordServiceTests
{
    private const int MinimumStrongScore = 3;

    private readonly PasswordService service = new();

    [Theory]
    [InlineData("Gx7#pLq!92vZ")]
    [InlineData("correct-horse-battery-staple-42")]
    [InlineData("Tr0ub4dor&3-Lighthouse")]
    public void Post_StrongPassword_ReturnsScoreAtLeastThree(string password)
    {
        var score = service.Post(password);

        Assert.True(score >= MinimumStrongScore, $"Expected a strong score for '{password}', got {score}.");
    }

    [Theory]
    [InlineData("123")]
    [InlineData("password")]
    [InlineData("qwerty")]
    [InlineData("11111111")]
    public void Post_WeakPassword_ReturnsScoreBelowThree(string password)
    {
        var score = service.Post(password);

        Assert.True(score < MinimumStrongScore, $"Expected a weak score for '{password}', got {score}.");
    }

    [Theory]
    [InlineData("a")]
    [InlineData("Gx7#pLq!92vZ")]
    [InlineData("a-very-long-passphrase-with-many-many-words-inside-it")]
    public void Post_AnyPassword_ReturnsScoreBetweenZeroAndFour(string password)
    {
        var score = service.Post(password);

        Assert.InRange(score, 0, 4);
    }

    [Fact]
    public void Post_EmptyPassword_ReturnsZero()
    {
        var score = service.Post(string.Empty);

        Assert.Equal(0, score);
    }
}
