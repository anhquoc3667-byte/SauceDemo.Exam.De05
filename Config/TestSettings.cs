using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace SauceDemo.Exam.De05.Config;

/// <summary>
/// Đọc cấu hình kiểm thử từ appsettings.json và hỗ trợ ghi đè bằng biến môi trường trên CI.
/// </summary>
public class TestSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Browser { get; set; } = "Chrome";
    public bool Headless { get; set; } = false;
    public int TimeoutSeconds { get; set; } = 10;
    public string WindowSize { get; set; } = "1920,1080";
    public string Username { get; set; } = "standard_user";
    public string Password { get; set; } = "secret_sauce";

    public static TestSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(TestContext.CurrentContext.TestDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = new TestSettings();
        config.Bind(settings);

        // Cho phép ghi đè trên CI (GitHub Actions) hoặc dòng lệnh mà không cần sửa file JSON.
        var envHeadless = Environment.GetEnvironmentVariable("HEADLESS");
        if (bool.TryParse(envHeadless, out var isHeadless))
        {
            settings.Headless = isHeadless;
        }

        var envBaseUrl = Environment.GetEnvironmentVariable("BASE_URL");
        if (!string.IsNullOrWhiteSpace(envBaseUrl))
        {
            settings.BaseUrl = envBaseUrl;
        }

        var envBrowser = Environment.GetEnvironmentVariable("BROWSER");
        if (!string.IsNullOrWhiteSpace(envBrowser))
        {
            settings.Browser = envBrowser;
        }

        var envTimeout = Environment.GetEnvironmentVariable("TIMEOUT_SECONDS");
        if (int.TryParse(envTimeout, out var timeoutSeconds) && timeoutSeconds > 0)
        {
            settings.TimeoutSeconds = timeoutSeconds;
        }

        var envWindowSize = Environment.GetEnvironmentVariable("WINDOW_SIZE");
        if (!string.IsNullOrWhiteSpace(envWindowSize))
        {
            settings.WindowSize = envWindowSize;
        }

        var envUsername = Environment.GetEnvironmentVariable("SAUCE_USERNAME");
        if (!string.IsNullOrWhiteSpace(envUsername))
        {
            settings.Username = envUsername;
        }

        var envPassword = Environment.GetEnvironmentVariable("SAUCE_PASSWORD");
        if (!string.IsNullOrWhiteSpace(envPassword))
        {
            settings.Password = envPassword;
        }

        return settings;
    }
}
