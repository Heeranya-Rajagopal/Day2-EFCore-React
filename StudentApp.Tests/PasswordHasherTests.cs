using StudentApp.Api.Services;
using Xunit;

namespace StudentApp.Tests;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void Hash_DoesNotContainThePlainPassword()
    {
        string hash = _hasher.Hash("MyPassword123");

        Assert.DoesNotContain("MyPassword123", hash);
    }

    [Fact]
    public void Verify_CorrectPassword_ReturnsTrue()
    {
        string hash = _hasher.Hash("MyPassword123");

        Assert.True(_hasher.Verify("MyPassword123", hash));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        string hash = _hasher.Hash("MyPassword123");

        Assert.False(_hasher.Verify("mypassword123", hash));
    }

    [Fact]
    public void Hash_SamePasswordTwice_GivesDifferentHashesBecauseOfSalt()
    {
        Assert.NotEqual(_hasher.Hash("MyPassword123"), _hasher.Hash("MyPassword123"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-valid-hash")]
    [InlineData("100000.%%%.%%%")]
    public void Verify_MalformedStoredHash_ReturnsFalse(string storedHash)
    {
        Assert.False(_hasher.Verify("anything", storedHash));
    }
}
