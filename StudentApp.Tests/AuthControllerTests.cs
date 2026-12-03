using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentApp.Api.Controllers;
using StudentApp.Api.Data;
using StudentApp.Api.Models;
using StudentApp.Api.Services;
using Xunit;

namespace StudentApp.Tests;

/// <summary>Unit tests for registration and login with mocked repository, hasher and token service.</summary>
public class AuthControllerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<ITokenService> _tokens = new();
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _controller = new AuthController(_users.Object, _hasher.Object, _tokens.Object);
    }

    private static RegisterRequest ValidRegistration() => new()
    {
        Name = "Asha Raman",
        DateOfBirth = new DateTime(2000, 5, 17),
        Designation = "Student",
        Email = "Asha@Example.com",
        Password = "secret1"
    };

    // ---------------- Register ----------------

    [Fact]
    public void Register_ValidRequest_Returns201_AndStoresHashedPasswordAndLowercaseEmail()
    {
        _users.Setup(u => u.GetByEmail(It.IsAny<string>())).Returns((User?)null);
        _hasher.Setup(h => h.Hash("secret1")).Returns("HASHED");
        _users.Setup(u => u.Create(It.IsAny<User>())).Returns(1);

        var result = _controller.Register(ValidRegistration());

        Assert.Equal(201, Assert.IsType<ObjectResult>(result).StatusCode);
        _users.Verify(u => u.Create(It.Is<User>(x =>
            x.PasswordHash == "HASHED" &&
            x.Email == "asha@example.com" &&
            x.Designation == "Student")), Times.Once);
    }

    [Fact]
    public void Register_DuplicateEmail_ReturnsConflict()
    {
        _users.Setup(u => u.GetByEmail("asha@example.com")).Returns(new User { Id = 7, Email = "asha@example.com" });

        var result = _controller.Register(ValidRegistration());

        Assert.IsType<ConflictObjectResult>(result);
        _users.Verify(u => u.Create(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void Register_NullBody_ReturnsBadRequest()
    {
        var result = _controller.Register(null);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData("", "Student", "a@b.com", "secret1")]          // blank name
    [InlineData("Asha", "Principal", "a@b.com", "secret1")]    // invalid designation
    [InlineData("Asha", "Student", "not-an-email", "secret1")] // invalid email
    [InlineData("Asha", "Student", "a@b.com", "123")]          // password too short
    public void Register_InvalidFields_ReturnsBadRequest(string name, string designation, string email, string password)
    {
        var request = ValidRegistration();
        request.Name = name;
        request.Designation = designation;
        request.Email = email;
        request.Password = password;

        var result = _controller.Register(request);

        Assert.IsType<BadRequestObjectResult>(result);
        _users.Verify(u => u.Create(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void Register_FutureDateOfBirth_ReturnsBadRequest()
    {
        var request = ValidRegistration();
        request.DateOfBirth = DateTime.Today.AddDays(1);

        var result = _controller.Register(request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Register_WhenDatabaseFails_Returns500()
    {
        _users.Setup(u => u.GetByEmail(It.IsAny<string>())).Throws(new DataAccessException("SQL Server is down"));

        var result = _controller.Register(ValidRegistration());

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    // ---------------- Login ----------------

    [Fact]
    public void Login_CorrectCredentials_ReturnsTokenAndRole()
    {
        var user = new User { Id = 1, Name = "Teach", Email = "teach@example.com", Designation = "Teacher", PasswordHash = "HASHED" };
        _users.Setup(u => u.GetByEmail("teach@example.com")).Returns(user);
        _hasher.Setup(h => h.Verify("secret1", "HASHED")).Returns(true);
        _tokens.Setup(t => t.CreateToken(user)).Returns("jwt-token");

        var result = _controller.Login(new LoginRequest { Email = "Teach@Example.com", Password = "secret1" });

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<AuthResponse>(ok.Value);
        Assert.Equal("jwt-token", body.Token);
        Assert.Equal("Teacher", body.Role);
    }

    [Fact]
    public void Login_WrongPassword_ReturnsUnauthorized()
    {
        var user = new User { Id = 1, Email = "teach@example.com", Designation = "Teacher", PasswordHash = "HASHED" };
        _users.Setup(u => u.GetByEmail("teach@example.com")).Returns(user);
        _hasher.Setup(h => h.Verify(It.IsAny<string>(), "HASHED")).Returns(false);

        var result = _controller.Login(new LoginRequest { Email = "teach@example.com", Password = "wrong" });

        Assert.IsType<UnauthorizedObjectResult>(result);
        _tokens.Verify(t => t.CreateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void Login_UnknownEmail_ReturnsUnauthorized()
    {
        _users.Setup(u => u.GetByEmail(It.IsAny<string>())).Returns((User?)null);

        var result = _controller.Login(new LoginRequest { Email = "nobody@example.com", Password = "secret1" });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Theory]
    [InlineData("", "secret1")]
    [InlineData("a@b.com", "")]
    public void Login_MissingFields_ReturnsBadRequest(string email, string password)
    {
        var result = _controller.Login(new LoginRequest { Email = email, Password = password });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Login_NullBody_ReturnsBadRequest()
    {
        var result = _controller.Login(null);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Login_WhenDatabaseFails_Returns500()
    {
        _users.Setup(u => u.GetByEmail(It.IsAny<string>())).Throws(new DataAccessException("SQL Server is down"));

        var result = _controller.Login(new LoginRequest { Email = "a@b.com", Password = "secret1" });

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }
}
