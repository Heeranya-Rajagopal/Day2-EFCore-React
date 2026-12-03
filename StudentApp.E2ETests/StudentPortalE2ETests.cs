using OpenQA.Selenium;
using Xunit;

namespace StudentApp.E2ETests;

/// <summary>
/// End-to-end tests: a real Chrome browser drives the real website, which talks to the real API and database.
/// Run these LAST, after the unit tests pass, and only while the website is running on http://localhost:5200/.
/// </summary>
[Trait("Category", "E2E")]
public class StudentPortalE2ETests : E2ETestBase
{
    private const string Password = "Secret@123";

    // 1) Registration and login (Teacher) + JWT stored and remembered after a page refresh
    [Fact]
    public void Teacher_CanRegister_Login_AndSessionSurvivesRefresh()
    {
        string email = UniqueEmail("teacher");

        Register("E2E Teacher", "Teacher", email, Password);
        Assert.Contains("Registration successful", Find("auth-message").Text);

        Login(email, Password);
        Find("logout-btn");

        Assert.Equal("Teacher", Find("user-role").Text.Trim());

        // JWT-based session: the token is stored in the browser and is a real 3-part JWT
        string session = (string)((IJavaScriptExecutor)Driver)
            .ExecuteScript("return window.localStorage.getItem('studentApp.react.session');");
        Assert.Contains("\"token\":\"", session);
        Assert.Equal(3, ExtractToken(session).Split('.').Length);

        // after a refresh the user is still logged in
        Driver.Navigate().Refresh();
        Assert.Equal("Teacher", Find("user-role").Text.Trim());
    }

    // 1b) Login failure is reported to the user
    [Fact]
    public void Login_WithWrongPassword_ShowsAnError()
    {
        Login("teacher@demo.com", "definitely-wrong");

        Assert.Contains("Invalid email or password", Find("auth-error").Text);
        Assert.False(Exists("logout-btn"));
    }

    // 2) Teacher performs the full CRUD cycle through the UI
    [Fact]
    public void Teacher_CanCreate_Edit_AndDeleteAStudent()
    {
        RegisterAndLogin("E2E Teacher", "Teacher", UniqueEmail("crud"), Password);
        string name = "E2E Student " + Guid.NewGuid().ToString("N")[..6];

        // CREATE
        Type("student-name-input", name);
        Type("student-course-input", "Selenium Testing");
        Type("student-marks-input", "70");
        Find("student-save-btn").Click();
        IWebElement row = WaitForRow(name);
        Assert.Contains("Selenium Testing", row.Text);
        Assert.Contains("70", row.Text);

        // UPDATE
        row.FindElement(By.CssSelector("[data-testid^='edit-btn-']")).Click();
        Type("student-marks-input", "95");
        Find("student-save-btn").Click();
        WaitFor(() => FindRow(name)?.Text.Contains("95") == true ? FindRow(name) : null, "the updated marks (95)");

        // DELETE (the page asks for confirmation with a browser dialog)
        WaitForRow(name).FindElement(By.CssSelector("[data-testid^='delete-btn-']")).Click();
        WaitFor(() => { Driver.SwitchTo().Alert().Accept(); return (object)true; }, "the delete confirmation dialog");
        WaitFor(() => FindRow(name) is null ? (object)true : null, "the student row to disappear");
    }

    // 3) Student has read-only access through the browser
    [Fact]
    public void Student_HasReadOnlyAccess_NoAddEditOrDeleteControls()
    {
        RegisterAndLogin("E2E Student", "Student", UniqueEmail("student"), Password);

        Assert.Equal("Student", Find("user-role").Text.Trim());
        Assert.Contains("view records but not change them", Find("readonly-notice").Text);

        // records are visible...
        WaitFor(() => Driver.FindElements(TestId("student-row")).FirstOrDefault(), "student rows to load");

        // ...but nothing to change them
        Assert.False(Exists("student-form"));
        Assert.False(Exists("student-save-btn"));
        Assert.Empty(Driver.FindElements(By.CssSelector("[data-testid^='edit-btn-']")));
        Assert.Empty(Driver.FindElements(By.CssSelector("[data-testid^='delete-btn-']")));
    }

    // 4) Logout returns to the login page and removes the session
    [Fact]
    public void Logout_ReturnsToLoginPage_AndClearsTheSession()
    {
        RegisterAndLogin("E2E Teacher", "Teacher", UniqueEmail("logout"), Password);

        Find("logout-btn").Click();

        Find("login-submit");               // login form is back
        Assert.False(Exists("logout-btn"));
        object? session = ((IJavaScriptExecutor)Driver)
            .ExecuteScript("return window.localStorage.getItem('studentApp.react.session');");
        Assert.Null(session);

        // and a refresh does not bring the old session back
        Driver.Navigate().Refresh();
        Find("login-submit");
    }

    private static string ExtractToken(string sessionJson)
    {
        const string marker = "\"token\":\"";
        int start = sessionJson.IndexOf(marker, StringComparison.Ordinal) + marker.Length;
        int end = sessionJson.IndexOf('"', start);
        return sessionJson[start..end];
    }
}
