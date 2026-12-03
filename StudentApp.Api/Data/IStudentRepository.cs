using StudentApp.Api.Models;

namespace StudentApp.Api.Data;

public interface IStudentRepository
{
    List<Student> GetAll();
    Student? GetById(int id);

    /// <summary>Inserts a student and returns the new Id.</summary>
    int Create(Student student);

    /// <summary>Returns false when no row with this Id exists.</summary>
    bool Update(Student student);

    /// <summary>Returns false when no row with this Id exists.</summary>
    bool Delete(int id);
}
