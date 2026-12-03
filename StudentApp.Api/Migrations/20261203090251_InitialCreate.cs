using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Course = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Marks = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.CheckConstraint("CK_Students_Marks", "[Marks] >= 0 AND [Marks] <= 100");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "date", nullable: false),
                    Designation = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.CheckConstraint("CK_Users_Designation", "[Designation] IN ('Teacher', 'Student')");
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Course", "Marks", "Name" },
                values: new object[,]
                {
                    { 1, "Human Resource Management", 86, "Asha Raman" },
                    { 2, "Operations Management", 78, "Karthik S" },
                    { 3, "Organisational Behaviour", 91, "Meena Iyer" },
                    { 4, "Financial Management", 72, "Rahul Menon" },
                    { 5, "Marketing Management", 88, "Priya Nair" },
                    { 6, "Business Analytics", 65, "Arjun Krishnan" },
                    { 7, "Human Resource Management", 94, "Divya Lakshmi" },
                    { 8, "Supply Chain Management", 58, "Suresh Babu" },
                    { 9, "Organisational Behaviour", 81, "Nandhini R" },
                    { 10, "Operations Management", 69, "Vignesh Kumar" },
                    { 11, "Marketing Management", 76, "Harini Subbu" },
                    { 12, "Financial Management", 84, "Mohammed Faizal" },
                    { 13, "Business Analytics", 90, "Sangeetha M" },
                    { 14, "Supply Chain Management", 47, "Dinesh Raj" },
                    { 15, "Human Resource Management", 79, "Kavya Sri" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "DateOfBirth", "Designation", "Email", "Name", "PasswordHash" },
                values: new object[,]
                {
                    { 1, new DateTime(1985, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Teacher", "teacher@demo.com", "Demo Teacher", "100000.DhZWaKlqizjG4YDYUsTPFw==.uSbBO83Mg6pkRzxlJiBcSoSE2+AfDDQXOw3VkxNZEGQ=" },
                    { 2, new DateTime(2001, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Student", "student@demo.com", "Demo Student", "100000.YLmelKCfw8p6LGrxARMUQg==.1qlg5tXPPDHnEdb0k9Lba1WuAfbIR5sIfJXb+b6qBBo=" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
