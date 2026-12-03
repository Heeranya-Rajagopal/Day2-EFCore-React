using Microsoft.EntityFrameworkCore;
using StudentApp.Api.Models;

namespace StudentApp.Api.Data;

/// <summary>
/// Repository over the EF Core DbContext. Controllers only know IStudentRepository,
/// so unit tests can replace this class with a Moq mock (no database needed).
/// Any EF / SQL failure is wrapped in DataAccessException.
/// </summary>
public class EfStudentRepository : IStudentRepository
{
    private readonly AppDbContext _db;

    public EfStudentRepository(AppDbContext db)
    {
        _db = db;
    }

    public List<Student> GetAll() =>
        Run("read the students", () => _db.Students.AsNoTracking().OrderBy(s => s.Id).ToList());

    public Student? GetById(int id) =>
        Run("read the student", () => _db.Students.AsNoTracking().FirstOrDefault(s => s.Id == id));

    public int Create(Student student) =>
        Run("create the student", () =>
        {
            student.Id = 0;                 // let SQL Server generate the Id
            _db.Students.Add(student);
            _db.SaveChanges();
            return student.Id;
        });

    public bool Update(Student student) =>
        Run("update the student", () =>
        {
            Student? existing = _db.Students.Find(student.Id);
            if (existing is null)
            {
                return false;
            }

            existing.Name = student.Name;
            existing.Course = student.Course;
            existing.Marks = student.Marks;
            _db.SaveChanges();
            return true;
        });

    public bool Delete(int id) =>
        Run("delete the student", () =>
        {
            Student? existing = _db.Students.Find(id);
            if (existing is null)
            {
                return false;
            }

            _db.Students.Remove(existing);
            _db.SaveChanges();
            return true;
        });

    private static T Run<T>(string action, Func<T> work)
    {
        try
        {
            return work();
        }
        catch (Exception ex)
        {
            throw new DataAccessException($"Could not {action} in the database.", ex);
        }
    }
}
