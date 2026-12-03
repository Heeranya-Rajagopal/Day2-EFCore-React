using Microsoft.EntityFrameworkCore;
using StudentApp.Api.Data;
using StudentApp.Api.Models;
using Xunit;

namespace StudentApp.Tests;

/// <summary>
/// Tests the EF Core repositories against an in-memory database (no SQL Server needed).
/// Each test gets its own fresh database, pre-filled with the seed data from the migration model.
/// </summary>
public class EfRepositoryTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly EfStudentRepository _students;
    private readonly EfUserRepository _users;

    public EfRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();          // creates the schema and inserts the HasData seed rows

        _students = new EfStudentRepository(_db);
        _users = new EfUserRepository(_db);
    }

    public void Dispose() => _db.Dispose();

    // ---------------- Students ----------------

    [Fact]
    public void GetAll_ReturnsSeededStudents_InIdOrder()
    {
        List<Student> all = _students.GetAll();

        Assert.True(all.Count >= 15);
        Assert.Equal(all.Select(s => s.Id).OrderBy(i => i), all.Select(s => s.Id));
    }

    [Fact]
    public void Create_SavesStudent_AndReturnsGeneratedId()
    {
        int id = _students.Create(new Student { Name = "Test Student", Course = "Testing", Marks = 66 });

        Assert.True(id > 0);
        Student? saved = _students.GetById(id);
        Assert.NotNull(saved);
        Assert.Equal("Test Student", saved!.Name);
        Assert.Equal(66, saved.Marks);
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNull()
    {
        Assert.Null(_students.GetById(987654));
    }

    [Fact]
    public void Update_ExistingStudent_ChangesTheStoredValues()
    {
        bool updated = _students.Update(new Student { Id = 1, Name = "Asha Updated", Course = "New Course", Marks = 99 });

        Assert.True(updated);
        Student? saved = _students.GetById(1);
        Assert.Equal("Asha Updated", saved!.Name);
        Assert.Equal(99, saved.Marks);
    }

    [Fact]
    public void Update_UnknownId_ReturnsFalse()
    {
        bool updated = _students.Update(new Student { Id = 987654, Name = "Nobody", Course = "None", Marks = 1 });

        Assert.False(updated);
    }

    [Fact]
    public void Delete_ExistingStudent_RemovesTheRow()
    {
        bool deleted = _students.Delete(2);

        Assert.True(deleted);
        Assert.Null(_students.GetById(2));
    }

    [Fact]
    public void Delete_UnknownId_ReturnsFalse()
    {
        Assert.False(_students.Delete(987654));
    }

    [Fact]
    public void Repository_WhenDatabaseIsUnavailable_ThrowsDataAccessException()
    {
        _db.Dispose();      // simulate a broken connection: using a disposed context fails

        Assert.Throws<DataAccessException>(() => _students.GetAll());
    }

    // ---------------- Users ----------------

    [Fact]
    public void GetByEmail_FindsTheSeededDemoTeacher()
    {
        User? user = _users.GetByEmail("teacher@demo.com");

        Assert.NotNull(user);
        Assert.Equal("Teacher", user!.Designation);
    }

    [Fact]
    public void GetByEmail_UnknownEmail_ReturnsNull()
    {
        Assert.Null(_users.GetByEmail("nobody@example.com"));
    }

    [Fact]
    public void CreateUser_ThenGetByEmail_ReturnsTheNewUser()
    {
        int id = _users.Create(new User
        {
            Name = "New User",
            DateOfBirth = new DateTime(2000, 1, 1),
            Designation = "Student",
            Email = "new.user@example.com",
            PasswordHash = "hash"
        });

        User? found = _users.GetByEmail("new.user@example.com");

        Assert.True(id > 0);
        Assert.NotNull(found);
        Assert.Equal(id, found!.Id);
    }
}
