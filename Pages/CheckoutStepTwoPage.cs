using System.Globalization;
using System.Text.RegularExpressions;
using OpenQA.Selenium;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Page Object cho trang Xác nhận đơn hàng (/checkout-step-two.html).
/// </summary>
public class CheckoutStepTwoPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _summaryItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _summaryItemNames = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _subtotalLabel = By.CssSelector("[data-test='subtotal-label']");
    private readonly By _taxLabel = By.CssSelector("[data-test='tax-label']");
    private readonly By _totalLabel = By.CssSelector("[data-test='total-label']");
    private readonly By _finishButton = By.CssSelector("[data-test='finish']");
    private readonly By _cancelButton = By.CssSelector("[data-test='cancel']");

    public CheckoutStepTwoPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public CheckoutStepTwoPage WaitForPageLoaded()
    {
        WaitUrlContains("checkout-step-two.html");
        WaitVisible(_pageTitle);
        WaitVisible(_finishButton);
        return this;
    }

    public string GetPageTitle() => GetText(_pageTitle);

    public int GetOrderItemCount() => FindElements(_summaryItems).Count;

    public IReadOnlyList<string> GetOrderItemNames() =>
        FindElements(_summaryItemNames).Select(e => e.Text.Trim()).ToList();

    public decimal GetSubtotalAmount() => ParseCurrencyAmount(GetText(_subtotalLabel));

    public decimal GetTaxAmount() => ParseCurrencyAmount(GetText(_taxLabel));

    public decimal GetTotalAmount() => ParseCurrencyAmount(GetText(_totalLabel));

    public CheckoutCompletePage FinishOrder()
    {
        Click(_finishButton);
        var completePage = new CheckoutCompletePage(Driver, TimeoutSeconds);
        completePage.WaitForPageLoaded();
        return completePage;
    }

    public InventoryPage Cancel()
    {
        Click(_cancelButton);
        var inventoryPage = new InventoryPage(Driver, TimeoutSeconds);
        inventoryPage.WaitForPageLoaded();
        return inventoryPage;
    }

    private static decimal ParseCurrencyAmount(string labelText)
    {
        var match = Regex.Match(labelText, @"\$([0-9]+(?:\.[0-9]{1,2})?)");
        if (!match.Success)
        {
            throw new FormatException($"Không đọc được giá tiền từ chuỗi: '{labelText}'");
        }

        return decimal.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
    }
}
