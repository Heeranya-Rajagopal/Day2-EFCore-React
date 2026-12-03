using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApp.Api.Data;
using StudentApp.Api.Models;

namespace StudentApp.Api.Controllers;

/// <summary>
/// CRUD for student records.
/// Any logged-in user (Student or Teacher) can read; only Teachers can create, update or delete.
/// </summary>
[ApiController]
[Route("api/students")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IStudentRepository _repository;

    public StudentsController(IStudentRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            return Ok(_repository.GetAll());
        }
        catch (DataAccessException)
        {
            return DatabaseError();
        }
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new ApiMessage("Id must be a positive number."));
        }

        try
        {
            Student? student = _repository.GetById(id);
            return student is null
                ? NotFound(new ApiMessage($"Student {id} was not found."))
                : Ok(student);
        }
        catch (DataAccessException)
        {
            return DatabaseError();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public IActionResult Create([FromBody] Student? student)
    {
        string? error = Validate(student);
        if (error is not null)
        {
            return BadRequest(new ApiMessage(error));
        }

        try
        {
            student!.Id = _repository.Create(student);
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }
        catch (DataAccessException)
        {
            return DatabaseError();
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public IActionResult Update(int id, [FromBody] Student? student)
    {
        if (id <= 0)
        {
            return BadRequest(new ApiMessage("Id must be a positive number."));
        }

        string? error = Validate(student);
        if (error is not null)
        {
            return BadRequest(new ApiMessage(error));
        }

        try
        {
            student!.Id = id;
            return _repository.Update(student)
                ? Ok(student)
                : NotFound(new ApiMessage($"Student {id} was not found."));
        }
        catch (DataAccessException)
        {
            return DatabaseError();
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public IActionResult Delete(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new ApiMessage("Id must be a positive number."));
        }

        try
        {
            return _repository.Delete(id)
                ? NoContent()
                : NotFound(new ApiMessage($"Student {id} was not found."));
        }
        catch (DataAccessException)
        {
            return DatabaseError();
        }
    }

    private ObjectResult DatabaseError() =>
        StatusCode(500, new ApiMessage("A database error occurred. Please try again."));

    /// <summary>Returns an error message, or null when the student is valid.</summary>
    private static string? Validate(Student? student)
    {
        if (student is null)
            return "Request body is required.";
        if (string.IsNullOrWhiteSpace(student.Name) || student.Name.Length > 100)
            return "Name is required (maximum 100 characters).";
        if (string.IsNullOrWhiteSpace(student.Course) || student.Course.Length > 100)
            return "Course is required (maximum 100 characters).";
        if (student.Marks < 0 || student.Marks > 100)
            return "Marks must be between 0 and 100.";
        return null;
    }
}
