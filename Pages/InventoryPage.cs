using OpenQA.Selenium;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Page Object cho trang Danh sách sản phẩm (/inventory.html).
/// Toàn bộ locator đặt private trong lớp Page.
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _inventoryItems = By.CssSelector("[data-test='inventory-item']");

    private static By AddToCartButton(string itemSlug) =>
        By.CssSelector($"[data-test='add-to-cart-{itemSlug}']");

    private static By RemoveFromCartButton(string itemSlug) =>
        By.CssSelector($"[data-test='remove-{itemSlug}']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public InventoryPage WaitForPageLoaded()
    {
        WaitUrlContains("/inventory.html");
        WaitVisible(_pageTitle);
        WaitVisible(_cartLink);
        return this;
    }

    public string GetPageTitle() => GetText(_pageTitle);

    public int GetVisibleProductCount() => FindElements(_inventoryItems).Count;

    public InventoryPage AddItemToCart(string itemSlug)
    {
        Click(AddToCartButton(itemSlug));
        // Chờ nút chuyển sang Remove để đảm bảo trạng thái giỏ hàng đã cập nhật.
        WaitVisible(RemoveFromCartButton(itemSlug));
        return this;
    }

    public InventoryPage AddItemsToCart(IEnumerable<string> itemSlugs)
    {
        foreach (var slug in itemSlugs)
        {
            AddItemToCart(slug);
        }

        return this;
    }

    public int GetCartBadgeCount()
    {
        if (!IsElementDisplayed(_cartBadge))
        {
            return 0;
        }

        var raw = GetText(_cartBadge);
        return int.TryParse(raw, out var count) ? count : 0;
    }

    public bool IsCartBadgeCleared() => WaitInvisible(_cartBadge);

    public CartPage OpenCart()
    {
        Click(_cartLink);
        var cartPage = new CartPage(Driver, TimeoutSeconds);
        cartPage.WaitForPageLoaded();
        return cartPage;
    }
}
