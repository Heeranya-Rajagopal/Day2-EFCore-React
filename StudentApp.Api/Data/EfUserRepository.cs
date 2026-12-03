using Microsoft.EntityFrameworkCore;
using StudentApp.Api.Models;

namespace StudentApp.Api.Data;

/// <summary>EF Core implementation of IUserRepository.</summary>
public class EfUserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public EfUserRepository(AppDbContext db)
    {
        _db = db;
    }

    public User? GetByEmail(string email)
    {
        try
        {
            return _db.Users.AsNoTracking().FirstOrDefault(u => u.Email == email);
        }
        catch (Exception ex)
        {
            throw new DataAccessException("Could not read the user from the database.", ex);
        }
    }

    public int Create(User user)
    {
        try
        {
            user.Id = 0;                    // let SQL Server generate the Id
            _db.Users.Add(user);
            _db.SaveChanges();
            return user.Id;
        }
        catch (Exception ex)
        {
            throw new DataAccessException("Could not create the user in the database.", ex);
        }
    }
}
