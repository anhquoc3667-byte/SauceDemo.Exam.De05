using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Lớp cơ sở cho Page Object Model (Câu 1 & Câu 2).
/// Tập trung toàn bộ hàm chờ tường minh (WebDriverWait) dùng chung
/// để KHÔNG còn bất kỳ lệnh Thread.Sleep nào trong toàn bộ dự án.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;
    protected readonly int TimeoutSeconds;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
    {
        Driver = driver;
        TimeoutSeconds = timeoutSeconds;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    protected IWebElement WaitVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed ? el : null!;
        });
    }

    protected IWebElement WaitClickable(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return (el.Displayed && el.Enabled) ? el : null!;
        });
    }

    protected bool WaitInvisible(By locator)
    {
        return Wait.Until(d =>
        {
            var elements = d.FindElements(locator);
            return elements.Count == 0 || elements.All(e => !e.Displayed);
        });
    }

    protected bool WaitUrlContains(string urlFragment)
    {
        return Wait.Until(d => d.Url.Contains(urlFragment, StringComparison.OrdinalIgnoreCase));
    }

    protected IReadOnlyCollection<IWebElement> FindElements(By locator) => Driver.FindElements(locator);

    protected bool IsElementDisplayed(By locator)
    {
        try
        {
            var elements = Driver.FindElements(locator);
            return elements.Count > 0 && elements[0].Displayed;
        }
        catch (StaleElementReferenceException)
        {
            return false;
        }
    }

    protected void Click(By locator) => WaitClickable(locator).Click();

    protected void Type(By locator, string text)
    {
        var el = WaitVisible(locator);
        el.Clear();
        el.SendKeys(text);
    }

    protected string GetText(By locator) => WaitVisible(locator).Text.Trim();

    public string CurrentUrl => Driver.Url;
}
