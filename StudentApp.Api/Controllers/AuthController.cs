using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;
using StudentApp.Api.Data;
using StudentApp.Api.Models;
using StudentApp.Api.Services;

namespace StudentApp.Api.Controllers;

/// <summary>Registration and login. Both endpoints are public.</summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;

    public AuthController(IUserRepository users, IPasswordHasher hasher, ITokenService tokens)
    {
        _users = users;
        _hasher = hasher;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest? request)
    {
        if (request is null)
        {
            return BadRequest(new ApiMessage("Request body is required."));
        }

        string? error = ValidateRegistration(request, out string designation);
        if (error is not null)
        {
            return BadRequest(new ApiMessage(error));
        }

        try
        {
            string email = request.Email.Trim().ToLowerInvariant();
            if (_users.GetByEmail(email) is not null)
            {
                return Conflict(new ApiMessage("An account with this email already exists."));
            }

            var user = new User
            {
                Name = request.Name.Trim(),
                DateOfBirth = request.DateOfBirth.Date,
                Designation = designation,
                Email = email,
                PasswordHash = _hasher.Hash(request.Password)
            };
            _users.Create(user);

            return StatusCode(201, new ApiMessage("Registration successful. Please log in."));
        }
        catch (DataAccessException)
        {
            return StatusCode(500, new ApiMessage("A database error occurred. Please try again."));
        }
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest? request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new ApiMessage("Email and password are required."));
        }

        try
        {
            string email = request.Email.Trim().ToLowerInvariant();
            User? user = _users.GetByEmail(email);

            if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
            {
                // Same message for both cases so attackers cannot discover which emails exist.
                return Unauthorized(new ApiMessage("Invalid email or password."));
            }

            return Ok(new AuthResponse
            {
                Token = _tokens.CreateToken(user),
                Name = user.Name,
                Email = user.Email,
                Role = user.Designation
            });
        }
        catch (DataAccessException)
        {
            return StatusCode(500, new ApiMessage("A database error occurred. Please try again."));
        }
    }

    /// <summary>Returns an error message, or null when the request is valid.</summary>
    private static string? ValidateRegistration(RegisterRequest request, out string designation)
    {
        designation = "";

        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 100)
            return "Name is required (maximum 100 characters).";

        if (request.DateOfBirth.Date >= DateTime.Today || request.DateOfBirth.Year < 1900)
            return "Date of birth must be a valid date in the past.";

        if (string.Equals(request.Designation?.Trim(), "Teacher", StringComparison.OrdinalIgnoreCase))
            designation = "Teacher";
        else if (string.Equals(request.Designation?.Trim(), "Student", StringComparison.OrdinalIgnoreCase))
            designation = "Student";
        else
            return "Designation must be either Teacher or Student.";

        if (!IsValidEmail(request.Email))
            return "A valid email address is required.";

        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 6)
            return "Password must be at least 6 characters long.";

        return null;
    }

    private static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Length > 150)
            return false;

        try
        {
            string trimmed = email.Trim();
            return string.Equals(new MailAddress(trimmed).Address, trimmed, StringComparison.OrdinalIgnoreCase);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
