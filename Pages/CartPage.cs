using OpenQA.Selenium;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Page Object cho trang Giỏ hàng (/cart.html).
/// Toàn bộ locator đặt private trong lớp Page.
/// </summary>
public class CartPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _cartItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _cartItemNames = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _checkoutButton = By.CssSelector("[data-test='checkout']");
    private readonly By _continueShoppingButton = By.CssSelector("[data-test='continue-shopping']");

    public CartPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public CartPage WaitForPageLoaded()
    {
        WaitUrlContains("cart.html");
        WaitVisible(_pageTitle);
        WaitVisible(_checkoutButton);
        return this;
    }

    public string GetPageTitle() => GetText(_pageTitle);

    public int GetCartItemCount() => FindElements(_cartItems).Count;

    public IReadOnlyList<string> GetCartItemNames() =>
        FindElements(_cartItemNames).Select(e => e.Text.Trim()).ToList();

    public CheckoutStepOnePage ProceedToCheckout()
    {
        Click(_checkoutButton);
        var stepOnePage = new CheckoutStepOnePage(Driver, TimeoutSeconds);
        stepOnePage.WaitForPageLoaded();
        return stepOnePage;
    }

    public InventoryPage ContinueShopping()
    {
        Click(_continueShoppingButton);
        var inventoryPage = new InventoryPage(Driver, TimeoutSeconds);
        inventoryPage.WaitForPageLoaded();
        return inventoryPage;
    }
}
