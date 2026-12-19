using System.Text.RegularExpressions;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using SauceDemo.Exam.De05.Config;

namespace SauceDemo.Exam.De05.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Câu 3 & Câu 4):
/// - Đọc cấu hình từ appsettings.json (BaseUrl, Browser, Headless, TimeoutSeconds, WindowSize, Credentials).
/// - Ghi log tiến trình bắt đầu / kết thúc từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        Driver = CreateDriver(Settings);

        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.FullName} | Browser={Settings.Browser} | Headless={Settings.Headless} | Timeout={Settings.TimeoutSeconds}s");
    }

    [TearDown]
    public void BaseTearDown()
    {
        try
        {
            var outcome = TestContext.CurrentContext.Result.Outcome.Status;
            var testName = TestContext.CurrentContext.Test.Name;
            TestContext.Progress.WriteLine($"[END]   {TestContext.CurrentContext.Test.FullName} | Status={outcome}");

            if (outcome == TestStatus.Failed && Driver is ITakesScreenshot)
            {
                var savedPath = CaptureScreenshot($"FAIL_{testName}_{DateTime.Now:yyyyMMdd_HHmmss_fff}");
                if (!string.IsNullOrEmpty(savedPath))
                {
                    TestContext.Progress.WriteLine($"[SCREENSHOT] Đã lưu ảnh lỗi tại: {savedPath}");
                    TestContext.AddTestAttachment(savedPath, "Ảnh chụp màn hình khi test FAIL");
                }
            }
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"[WARN] Không thể chụp ảnh màn hình trong TearDown: {ex.Message}");
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }

    protected void LogStep(string message)
    {
        TestContext.Progress.WriteLine($"[STEP]  [{TestContext.CurrentContext.Test.Name}] {message}");
    }

    protected string CaptureScreenshot(string fileNameWithoutExt)
    {
        if (Driver is not ITakesScreenshot takesScreenshot)
        {
            return string.Empty;
        }

        var screenshotsDir = ResolveScreenshotsDirectory();
        Directory.CreateDirectory(screenshotsDir);

        var safeName = Regex.Replace(fileNameWithoutExt, @"[^a-zA-Z0-9_\-]", "_");
        var filePath = Path.Combine(screenshotsDir, $"{safeName}.png");

        var screenshot = takesScreenshot.GetScreenshot();
        screenshot.SaveAsFile(filePath);
        return filePath;
    }

    private static string ResolveScreenshotsDirectory()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir is not null)
        {
            if (dir.GetFiles("*.csproj").Length > 0)
            {
                return Path.Combine(dir.FullName, "screenshots");
            }

            dir = dir.Parent;
        }

        return Path.Combine(TestContext.CurrentContext.TestDirectory, "screenshots");
    }

    private static IWebDriver CreateDriver(TestSettings settings)
    {
        var browser = settings.Browser.Trim().ToLowerInvariant();
        return browser switch
        {
            "chrome" => CreateChromeDriver(settings),
            "edge" => CreateEdgeDriver(settings),
            "firefox" => CreateFirefoxDriver(settings),
            _ => throw new NotSupportedException($"Trình duyệt không được hỗ trợ trong cấu hình: '{settings.Browser}'.")
        };
    }

    private static IWebDriver CreateChromeDriver(TestSettings settings)
    {
        var options = new ChromeOptions();
        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={settings.WindowSize}");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-gpu");
        // Giảm popup lưu mật khẩu / leak detection của Chrome để test E2E ổn định.
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        return new ChromeDriver(options);
    }

    private static IWebDriver CreateEdgeDriver(TestSettings settings)
    {
        var options = new EdgeOptions();
        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={settings.WindowSize}");
        return new EdgeDriver(options);
    }

    private static IWebDriver CreateFirefoxDriver(TestSettings settings)
    {
        var options = new FirefoxOptions();
        if (settings.Headless)
        {
            options.AddArgument("--headless");
        }

        var parts = settings.WindowSize.Split(',');
        if (parts.Length == 2 && int.TryParse(parts[0], out var width) && int.TryParse(parts[1], out var height))
        {
            options.AddArgument($"--width={width}");
            options.AddArgument($"--height={height}");
        }

        return new FirefoxDriver(options);
    }
}
