using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentApp.Api.Controllers;
using StudentApp.Api.Data;
using StudentApp.Api.Models;
using Xunit;

namespace StudentApp.Tests;

/// <summary>
/// Unit tests for StudentsController. The data layer (IStudentRepository) is mocked with Moq,
/// so these tests never touch SQL Server. Every test follows Arrange - Act - Assert.
/// </summary>
public class StudentsControllerTests
{
    private readonly Mock<IStudentRepository> _repo = new();
    private readonly StudentsController _controller;

    public StudentsControllerTests()
    {
        _controller = new StudentsController(_repo.Object);
    }

    private static Student ValidStudent() => new() { Name = "Asha Raman", Course = "HRM", Marks = 86 };

    // ---------------- Valid inputs / expected outputs ----------------

    [Fact]
    public void GetAll_ReturnsOkWithAllStudents()
    {
        // Arrange
        var students = new List<Student>
        {
            new() { Id = 1, Name = "Asha", Course = "HRM", Marks = 86 },
            new() { Id = 2, Name = "Karthik", Course = "OM", Marks = 78 }
        };
        _repo.Setup(r => r.GetAll()).Returns(students);

        // Act
        var result = _controller.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsAssignableFrom<List<Student>>(ok.Value);
        Assert.Equal(2, body.Count);
    }

    [Fact]
    public void GetById_ExistingStudent_ReturnsOk()
    {
        _repo.Setup(r => r.GetById(1)).Returns(new Student { Id = 1, Name = "Asha", Course = "HRM", Marks = 86 });

        var result = _controller.GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Asha", Assert.IsType<Student>(ok.Value).Name);
    }

    [Fact]
    public void Create_ValidStudent_ReturnsCreatedAndSavesOnce()
    {
        _repo.Setup(r => r.Create(It.IsAny<Student>())).Returns(10);

        var result = _controller.Create(ValidStudent());

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(10, Assert.IsType<Student>(created.Value).Id);
        _repo.Verify(r => r.Create(It.IsAny<Student>()), Times.Once);
    }

    [Fact]
    public void Update_ExistingStudent_ReturnsOkWithRouteId()
    {
        _repo.Setup(r => r.Update(It.IsAny<Student>())).Returns(true);

        var result = _controller.Update(5, ValidStudent());

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(5, Assert.IsType<Student>(ok.Value).Id);
        _repo.Verify(r => r.Update(It.Is<Student>(s => s.Id == 5)), Times.Once);
    }

    [Fact]
    public void Delete_ExistingStudent_ReturnsNoContent()
    {
        _repo.Setup(r => r.Delete(3)).Returns(true);

        var result = _controller.Delete(3);

        Assert.IsType<NoContentResult>(result);
        _repo.Verify(r => r.Delete(3), Times.Once);
    }

    // ---------------- Edge cases: null / invalid / missing ----------------

    [Fact]
    public void GetById_UnknownId_ReturnsNotFound()
    {
        _repo.Setup(r => r.GetById(99)).Returns((Student?)null);

        var result = _controller.GetById(99);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void GetById_NonPositiveId_ReturnsBadRequest(int id)
    {
        var result = _controller.GetById(id);

        Assert.IsType<BadRequestObjectResult>(result);
        _repo.Verify(r => r.GetById(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void Create_NullStudent_ReturnsBadRequest()
    {
        var result = _controller.Create(null);

        Assert.IsType<BadRequestObjectResult>(result);
        _repo.Verify(r => r.Create(It.IsAny<Student>()), Times.Never);
    }

    [Theory]
    [InlineData("", "HRM", 50)]        // blank name
    [InlineData("   ", "HRM", 50)]     // whitespace name
    [InlineData("Asha", "", 50)]       // blank course
    [InlineData("Asha", "HRM", -1)]    // marks too low
    [InlineData("Asha", "HRM", 101)]   // marks too high
    public void Create_InvalidValues_ReturnsBadRequestAndDoesNotSave(string name, string course, int marks)
    {
        var student = new Student { Name = name, Course = course, Marks = marks };

        var result = _controller.Create(student);

        Assert.IsType<BadRequestObjectResult>(result);
        _repo.Verify(r => r.Create(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public void Update_UnknownStudent_ReturnsNotFound()
    {
        _repo.Setup(r => r.Update(It.IsAny<Student>())).Returns(false);

        var result = _controller.Update(42, ValidStudent());

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public void Update_NullStudent_ReturnsBadRequest()
    {
        var result = _controller.Update(1, null);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Delete_UnknownStudent_ReturnsNotFound()
    {
        _repo.Setup(r => r.Delete(77)).Returns(false);

        var result = _controller.Delete(77);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ---------------- Exception handling (database failures) ----------------

    [Fact]
    public void GetAll_WhenDatabaseFails_Returns500()
    {
        _repo.Setup(r => r.GetAll()).Throws(new DataAccessException("SQL Server is down"));

        var result = _controller.GetAll();

        var error = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, error.StatusCode);
    }

    [Fact]
    public void Create_WhenDatabaseFails_Returns500()
    {
        _repo.Setup(r => r.Create(It.IsAny<Student>())).Throws(new DataAccessException("SQL Server is down"));

        var result = _controller.Create(ValidStudent());

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    [Fact]
    public void Delete_WhenDatabaseFails_Returns500()
    {
        _repo.Setup(r => r.Delete(It.IsAny<int>())).Throws(new DataAccessException("SQL Server is down"));

        var result = _controller.Delete(1);

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    // ---------------- Role-based access (Students read-only, Teachers CRUD) ----------------

    [Fact]
    public void Controller_RequiresAnAuthenticatedUser()
    {
        var attribute = typeof(StudentsController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .FirstOrDefault();

        Assert.NotNull(attribute);
    }

    [Theory]
    [InlineData(nameof(StudentsController.Create))]
    [InlineData(nameof(StudentsController.Update))]
    [InlineData(nameof(StudentsController.Delete))]
    public void WriteEndpoints_AreRestrictedToTeachers(string methodName)
    {
        var method = typeof(StudentsController).GetMethod(methodName)!;

        var attribute = method
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .Single();

        Assert.Equal("Teacher", attribute.Roles);
    }

    [Theory]
    [InlineData(nameof(StudentsController.GetAll))]
    [InlineData(nameof(StudentsController.GetById))]
    public void ReadEndpoints_AreNotRestrictedToTeachers(string methodName)
    {
        var method = typeof(StudentsController).GetMethod(methodName)!;

        var roleRestrictions = method
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .Where(a => !string.IsNullOrEmpty(a.Roles));

        Assert.Empty(roleRestrictions);   // Students (and Teachers) may read
    }
}
