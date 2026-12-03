using StudentApp.Api.Models;

namespace StudentApp.Api.Data;

public interface IUserRepository
{
    /// <summary>Returns the user with this email, or null when none exists.</summary>
    User? GetByEmail(string email);

    /// <summary>Inserts a user and returns the new Id.</summary>
    int Create(User user);
}
