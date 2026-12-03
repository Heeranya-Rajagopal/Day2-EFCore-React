using StudentApp.Api.Models;

namespace StudentApp.Api.Data;

/// <summary>
/// Initial rows added by the migration (EF Core "seed data" via HasData).
/// Demo logins:   teacher@demo.com / Teacher@123    student@demo.com / Student@123
/// The passwords are stored as PBKDF2 hashes - exactly the format PasswordHasher produces.
/// </summary>
public static class SeedData
{
    public static readonly User[] Users =
    {
        new()
        {
            Id = 1, Name = "Demo Teacher", DateOfBirth = new DateTime(1985, 6, 15), Designation = "Teacher",
            Email = "teacher@demo.com",
            PasswordHash = "100000.DhZWaKlqizjG4YDYUsTPFw==.uSbBO83Mg6pkRzxlJiBcSoSE2+AfDDQXOw3VkxNZEGQ="
        },
        new()
        {
            Id = 2, Name = "Demo Student", DateOfBirth = new DateTime(2001, 3, 22), Designation = "Student",
            Email = "student@demo.com",
            PasswordHash = "100000.YLmelKCfw8p6LGrxARMUQg==.1qlg5tXPPDHnEdb0k9Lba1WuAfbIR5sIfJXb+b6qBBo="
        }
    };

    public static readonly Student[] Students =
    {
        new() { Id = 1,  Name = "Asha Raman",      Course = "Human Resource Management", Marks = 86 },
        new() { Id = 2,  Name = "Karthik S",       Course = "Operations Management",     Marks = 78 },
        new() { Id = 3,  Name = "Meena Iyer",      Course = "Organisational Behaviour",  Marks = 91 },
        new() { Id = 4,  Name = "Rahul Menon",     Course = "Financial Management",      Marks = 72 },
        new() { Id = 5,  Name = "Priya Nair",      Course = "Marketing Management",      Marks = 88 },
        new() { Id = 6,  Name = "Arjun Krishnan",  Course = "Business Analytics",        Marks = 65 },
        new() { Id = 7,  Name = "Divya Lakshmi",   Course = "Human Resource Management", Marks = 94 },
        new() { Id = 8,  Name = "Suresh Babu",     Course = "Supply Chain Management",   Marks = 58 },
        new() { Id = 9,  Name = "Nandhini R",      Course = "Organisational Behaviour",  Marks = 81 },
        new() { Id = 10, Name = "Vignesh Kumar",   Course = "Operations Management",     Marks = 69 },
        new() { Id = 11, Name = "Harini Subbu",    Course = "Marketing Management",      Marks = 76 },
        new() { Id = 12, Name = "Mohammed Faizal", Course = "Financial Management",      Marks = 84 },
        new() { Id = 13, Name = "Sangeetha M",     Course = "Business Analytics",        Marks = 90 },
        new() { Id = 14, Name = "Dinesh Raj",      Course = "Supply Chain Management",   Marks = 47 },
        new() { Id = 15, Name = "Kavya Sri",       Course = "Human Resource Management", Marks = 79 }
    };
}
