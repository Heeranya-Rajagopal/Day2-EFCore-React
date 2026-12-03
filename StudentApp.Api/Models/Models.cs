using System.ComponentModel.DataAnnotations;

namespace StudentApp.Api.Models;

/// <summary>
/// A registered account (Teacher or Student). This class is an EF Core ENTITY:
/// Code First turns it into the dbo.Users table.
/// Data Annotations ([Required], [StringLength]...) describe simple rules here;
/// the Fluent API in AppDbContext adds the rest (unique index, check constraint, seed data).
/// </summary>
public class User
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    public DateTime DateOfBirth { get; set; }

    [Required, StringLength(20)]
    public string Designation { get; set; } = "";   // "Teacher" or "Student"

    [Required, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(200)]
    public string PasswordHash { get; set; } = "";
}

/// <summary>The "record" teachers manage with CRUD. Becomes the dbo.Students table.</summary>
public class Student
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(100)]
    public string Course { get; set; } = "";

    [Range(0, 100)]
    public int Marks { get; set; }
}

public class RegisterRequest
{
    public string Name { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public string Designation { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public class LoginRequest
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public class AuthResponse
{
    public string Token { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
}

/// <summary>Simple { "message": "..." } body used for errors and confirmations.</summary>
public record ApiMessage(string Message);
