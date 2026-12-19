using OpenQA.Selenium;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Page Object cho trang Hoàn tất thanh toán (/checkout-complete.html).
/// </summary>
public class CheckoutCompletePage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _completeHeader = By.CssSelector("[data-test='complete-header']");
    private readonly By _completeText = By.CssSelector("[data-test='complete-text']");
    private readonly By _backHomeButton = By.CssSelector("[data-test='back-to-products']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public CheckoutCompletePage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public CheckoutCompletePage WaitForPageLoaded()
    {
        WaitUrlContains("checkout-complete.html");
        WaitVisible(_pageTitle);
        WaitVisible(_completeHeader);
        WaitVisible(_backHomeButton);
        return this;
    }

    public string GetPageTitle() => GetText(_pageTitle);

    public string GetCompleteHeader() => GetText(_completeHeader);

    public string GetCompleteMessage() => GetText(_completeText);

    public bool IsCartBadgeCleared() => WaitInvisible(_cartBadge);

    public InventoryPage ClickBackHome()
    {
        Click(_backHomeButton);
        var inventoryPage = new InventoryPage(Driver, TimeoutSeconds);
        inventoryPage.WaitForPageLoaded();
        return inventoryPage;
    }
}
