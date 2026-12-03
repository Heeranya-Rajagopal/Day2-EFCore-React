# Day 2 - Student Portal (EF Core Code First + React + Axios)

ASP.NET Core 8 Web API (EF Core **Code First**, JWT login, Teacher/Student roles) with a React 18 front end that calls the API using **Axios**.

| Project | What it is |
|---|---|
| `StudentApp.Api` | Web API + EF Core Code First (`Models`, `Data/AppDbContext.cs`, migrations) |
| `StudentApp.Web` | React + Axios source (Vite). `npm run build` outputs into `StudentApp.Api/wwwroot` |
| `StudentApp.Tests` | xUnit + Moq (controllers, hashing) and EF Core InMemory repository tests |
| `StudentApp.E2ETests` | Selenium (C#) browser tests |

Demo accounts: `teacher@demo.com / Teacher@123` and `student@demo.com / Student@123`.

## Run it

1. Open `StudentApp.sln` in Visual Studio. Build (Ctrl+Shift+B).
2. **Create the database from code (Code First):** Tools > NuGet Package Manager > Package Manager Console. Set *Default project* = `StudentApp.Api`, then run:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
   Check SSMS: database `StudentDbCodeFirst` with tables `Users` and `Students` (15 students seeded).
3. **Build the React site** (in a terminal, folder `StudentApp.Web`):
   ```
   npm install
   npm run build
   npm test
   ```
4. In Visual Studio choose the **IIS Express** profile and press F5 (or Ctrl+F5). Open http://localhost:5200/
5. Unit tests: Test > Run All Tests (excluding E2E), or `dotnet test StudentApp.Tests`.
6. Selenium tests: keep the site running (step 4), then run the tests in `StudentApp.E2ETests` (Test Explorer, trait `Category = E2E`).
