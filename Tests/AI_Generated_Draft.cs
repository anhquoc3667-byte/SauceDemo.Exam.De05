using NUnit.Framework;
using SauceDemo.Exam.De05.Pages;

namespace SauceDemo.Exam.De05.Tests;

/// <summary>
/// ĐÃ THẨM ĐỊNH & SỬA LỖI TỪ BẢN NHÁP AI (Câu 5 - AI_Audit_Report.md).
/// Các lỗi AI ban đầu đã được khắc phục hoàn toàn:
/// 1. Bịa locator By.Id("finish-btn") -> thay bằng [data-test='finish'] trong CheckoutStepTwoPage.
/// 2. Dùng Thread.Sleep(2000) -> thay bằng WebDriverWait trong BasePage / CheckoutCompletePage.
/// 3. Assert sai thông điệp "Order placed successfully!" -> sửa thành "Thank you for your order!".
/// 4. Thiếu attribute [Test], thiếu kế thừa BaseTest, vi phạm POM (gọi thẳng driver.FindElement) -> chuẩn hóa đầy đủ.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class AI_Generated_CheckoutE2EDraft : BaseTest
{
    [Test]
    public void FinishOrder_VerifiedAndRefactored()
    {
        LogStep("Đăng nhập và thêm sản phẩm để kiểm chứng lại kịch bản Finish Order đã sửa lỗi AI");
        var inventoryPage = new LoginPage(Driver, Settings.TimeoutSeconds)
            .Open(Settings.BaseUrl)
            .Login(Settings.Username, Settings.Password);

        inventoryPage.AddItemToCart("sauce-labs-backpack");

        var cartPage = inventoryPage.OpenCart();
        var stepOnePage = cartPage.ProceedToCheckout();
        var stepTwoPage = stepOnePage.FillAndContinue("Minh", "Nguyen", "700000");

        LogStep("Bấm nút Finish (locator chuẩn [data-test='finish']) và chờ trang complete hiển thị");
        var completePage = stepTwoPage.FinishOrder();

        Assert.Multiple(() =>
        {
            Assert.That(completePage.CurrentUrl, Does.Contain("checkout-complete.html"),
                "URL sau khi Finish phải là checkout-complete.html.");
            Assert.That(completePage.GetCompleteHeader(), Is.EqualTo("Thank you for your order!"),
                "Thông điệp thực tế trên SauceDemo là 'Thank you for your order!' (không phải 'Order placed successfully!').");
            Assert.That(completePage.IsCartBadgeCleared(), Is.True,
                "Badge giỏ hàng phải được xóa sạch sau khi Finish.");
        });

        CaptureScreenshot("03_ai_draft_refactored_complete");

        var returnedInventory = completePage.ClickBackHome();
        Assert.That(returnedInventory.CurrentUrl, Does.Contain("/inventory.html"),
            "Nút Back Home phải đưa người dùng về lại /inventory.html.");
    }
}
