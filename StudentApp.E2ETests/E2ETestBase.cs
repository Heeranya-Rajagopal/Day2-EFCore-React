using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;

// Browser tests share one database and one running website, so run them one after another.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace StudentApp.E2ETests;

/// <summary>
/// Shared helpers for the Selenium tests. Every test starts a fresh Chrome window (ChromeDriver),
/// opens the website and clears the browser storage so no earlier login is remembered.
///
/// The website must already be running (Visual Studio, IIS Express profile) at
/// http://localhost:5200/  -  change it with the environment variable E2E_BASE_URL.
/// Set E2E_HEADLESS=1 to run Chrome without showing the window.
/// </summary>
public abstract class E2ETestBase : IDisposable
{
    protected IWebDriver Driver { get; }
    protected string BaseUrl { get; }

    protected E2ETestBase()
    {
        BaseUrl = (Environment.GetEnvironmentVariable("E2E_BASE_URL") ?? "http://localhost:5200/").TrimEnd('/') + "/";

        var options = new ChromeOptions();
        options.AddArgument("--window-size=1400,1000");
        if (Environment.GetEnvironmentVariable("E2E_HEADLESS") == "1")
        {
            options.AddArgument("--headless=new");
        }

        Driver = new ChromeDriver(options);
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;

        Driver.Navigate().GoToUrl(BaseUrl);
        ((IJavaScriptExecutor)Driver).ExecuteScript("window.localStorage.clear();");
        Driver.Navigate().Refresh();
    }

    public void Dispose()
    {
        Driver.Quit();
        Driver.Dispose();
        GC.SuppressFinalize(this);
    }

    // ------------------------------------------------------------------
    // Finding elements (the React pages mark elements with data-testid)
    // ------------------------------------------------------------------

    protected static By TestId(string id) => By.CssSelector($"[data-testid='{id}']");

    protected IWebElement Find(string testId) =>
        WaitFor(() => Driver.FindElements(TestId(testId)).FirstOrDefault(e => e.Displayed),
                $"element '{testId}' to appear");

    protected bool Exists(string testId) => Driver.FindElements(TestId(testId)).Count > 0;

    protected void WaitUntilGone(string testId) =>
        WaitFor(() => Exists(testId) ? null : (object)true, $"element '{testId}' to disappear");

    /// <summary>Polls until the function returns something other than null/false (default: 10 seconds).</summary>
    protected static T WaitFor<T>(Func<T?> condition, string description, int seconds = 10) where T : class
    {
        DateTime end = DateTime.UtcNow.AddSeconds(seconds);
        while (DateTime.UtcNow < end)
        {
            try
            {
                T? result = condition();
                if (result is not null)
                {
                    return result;
                }
            }
            catch (Exception ex) when (ex is NoSuchElementException or StaleElementReferenceException
                                           or ElementNotInteractableException or InvalidOperationException)
            {
                // the page is still updating - try again
            }
            Thread.Sleep(150);
        }
        throw new TimeoutException($"Timed out after {seconds}s waiting for {description}.");
    }

    // ------------------------------------------------------------------
    // Typing into React inputs
    // ------------------------------------------------------------------

    protected void Type(string testId, string text)
    {
        IWebElement element = Find(testId);
        element.SendKeys(Keys.Control + "a");
        element.SendKeys(Keys.Delete);
        element.SendKeys(text);
    }

    /// <summary>Date inputs are locale dependent, so set the value the way React expects it.</summary>
    protected void SetDate(string testId, string isoDate)
    {
        IWebElement element = Find(testId);
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "var setter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;" +
            "setter.call(arguments[0], arguments[1]);" +
            "arguments[0].dispatchEvent(new Event('input', { bubbles: true }));",
            element, isoDate);
    }

    protected void Choose(string selectTestId, string optionValue) =>
        Find(selectTestId).FindElement(By.CssSelector($"option[value='{optionValue}']")).Click();

    // ------------------------------------------------------------------
    // Common user actions
    // ------------------------------------------------------------------

    protected static string UniqueEmail(string prefix) => $"{prefix}.{DateTime.UtcNow.Ticks}@e2e.test";

    protected void Register(string name, string designation, string email, string password)
    {
        Find("tab-register").Click();
        Type("reg-name", name);
        SetDate("reg-dob", "2000-05-17");
        Choose("reg-designation", designation);
        Type("reg-email", email);
        Type("reg-password", password);
        Find("reg-submit").Click();
    }

    protected void Login(string email, string password)
    {
        Type("login-email", email);
        Type("login-password", password);
        Find("login-submit").Click();
    }

    protected void RegisterAndLogin(string name, string designation, string email, string password)
    {
        Register(name, designation, email, password);
        Find("auth-message");               // "Registration successful" is shown on the login tab
        Login(email, password);
        Find("logout-btn");                 // only visible once logged in
    }

    protected IWebElement? FindRow(string studentName) =>
        Driver.FindElements(TestId("student-row")).FirstOrDefault(r => r.Text.Contains(studentName));

    protected IWebElement WaitForRow(string studentName) =>
        WaitFor(() => FindRow(studentName), $"the row for '{studentName}'");
}
