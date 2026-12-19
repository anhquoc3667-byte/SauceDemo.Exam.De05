using System.Text.Json;
using NUnit.Framework;
using SauceDemo.Exam.De05.Pages;
using SauceDemo.Exam.De05.TestData;

namespace SauceDemo.Exam.De05.Tests;

/// <summary>
/// Bộ kiểm thử luồng thanh toán E2E hoàn chỉnh (ĐÃ TÁI CẤU TRÚC từ code legacy).
/// Đáp ứng Câu 1, 2, 3, 4:
/// - Áp dụng hoàn toàn Page Object Model (không có By.* hoặc locator trong file Test).
/// - Loại bỏ toàn bộ Thread.Sleep, dùng WebDriverWait trong BasePage/Page Objects.
/// - Nạp dữ liệu kiểm thử hướng dữ liệu (Data-Driven) từ TestData/checkout_e2e_cases.json.
/// - Chạy song song theo Fixture ([Parallelizable(ParallelScope.Fixtures)]).
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LegacyCheckoutE2ETests : BaseTest
{
    public static IEnumerable<CheckoutCase> CheckoutCases()
    {
        var jsonPath = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "TestData",
            "checkout_e2e_cases.json");

        if (!File.Exists(jsonPath))
        {
            throw new FileNotFoundException($"Không tìm thấy file dữ liệu kiểm thử JSON: {jsonPath}");
        }

        var json = File.ReadAllText(jsonPath);
        var cases = JsonSerializer.Deserialize<List<CheckoutCase>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (cases is null || cases.Count == 0)
        {
            throw new InvalidOperationException("File checkout_e2e_cases.json không có dữ liệu test case hợp lệ.");
        }

        return cases;
    }

    [TestCaseSource(nameof(CheckoutCases))]
    public void CompleteOrder_E2E_HappyPath(CheckoutCase testCase)
    {
        // Bước 1: Mở trang và đăng nhập bằng thông tin từ appsettings.json
        LogStep($"Mở trang {Settings.BaseUrl} và đăng nhập");
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds).Open(Settings.BaseUrl);
        var inventoryPage = loginPage.Login(Settings.Username, Settings.Password);

        Assert.That(inventoryPage.CurrentUrl, Does.Contain("/inventory.html"),
            "Sau khi đăng nhập phải chuyển tới /inventory.html.");

        // Bước 2: Thêm các sản phẩm theo test case vào giỏ hàng
        LogStep($"Thêm {testCase.Items.Count} sản phẩm vào giỏ: {string.Join(", ", testCase.Items)}");
        inventoryPage.AddItemsToCart(testCase.Items);

        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(testCase.Items.Count),
            "Số lượng trên badge giỏ hàng phải khớp với số sản phẩm đã thêm.");

        // Bước 3: Mở giỏ hàng và kiểm tra URL + số lượng sản phẩm
        LogStep("Mở giỏ hàng (cart.html)");
        var cartPage = inventoryPage.OpenCart();
        Assert.That(cartPage.CurrentUrl, Does.Contain("cart.html"),
            "URL trang giỏ hàng phải chứa cart.html.");
        Assert.That(cartPage.GetCartItemCount(), Is.EqualTo(testCase.Items.Count),
            "Số sản phẩm trong giỏ hàng phải khớp với bộ dữ liệu JSON.");

        var cartItemNames = cartPage.GetCartItemNames();

        // Bước 4: Đi tới bước nhập thông tin giao hàng (checkout-step-one.html)
        LogStep("Chuyển sang checkout-step-one.html và nhập thông tin khách hàng");
        var stepOnePage = cartPage.ProceedToCheckout();
        Assert.That(stepOnePage.CurrentUrl, Does.Contain("checkout-step-one.html"),
            "URL bước nhập thông tin phải chứa checkout-step-one.html.");

        // Bước 5: Nhập thông tin khách hàng và chuyển sang bước xác nhận (checkout-step-two.html)
        var stepTwoPage = stepOnePage.FillAndContinue(
            testCase.FirstName,
            testCase.LastName,
            testCase.PostalCode);

        Assert.That(stepTwoPage.CurrentUrl, Does.Contain("checkout-step-two.html"),
            "URL bước xác nhận đơn hàng phải chứa checkout-step-two.html.");
        Assert.That(stepTwoPage.GetOrderItemCount(), Is.EqualTo(testCase.Items.Count),
            "Số sản phẩm ở trang tổng quan phải khớp với giỏ hàng.");
        Assert.That(stepTwoPage.GetOrderItemNames(), Is.EquivalentTo(cartItemNames),
            "Danh sách tên sản phẩm ở bước 2 phải khớp với giỏ hàng.");

        var subtotal = stepTwoPage.GetSubtotalAmount();
        var tax = stepTwoPage.GetTaxAmount();
        var total = stepTwoPage.GetTotalAmount();
        Assert.That(total, Is.EqualTo(subtotal + tax).Within(0.01m),
            $"Tổng tiền phải bằng Item total + Tax ({subtotal} + {tax} = {subtotal + tax}, thực tế {total}).");

        // Bước 6: Bấm Finish và xác minh trang hoàn tất (checkout-complete.html)
        LogStep("Bấm Finish và xác minh trang checkout-complete.html");
        var completePage = stepTwoPage.FinishOrder();

        Assert.Multiple(() =>
        {
            Assert.That(completePage.CurrentUrl, Does.Contain("checkout-complete.html"),
                "URL sau khi Finish phải chứa checkout-complete.html.");
            Assert.That(completePage.GetCompleteHeader(), Is.EqualTo("Thank you for your order!"),
                "Thông báo thành công phải là 'Thank you for your order!'.");
            Assert.That(completePage.GetCompleteMessage(), Does.Contain("dispatched"),
                "Mô tả hoàn tất phải xác nhận đơn hàng đang được gửi đi.");
            Assert.That(completePage.IsCartBadgeCleared(), Is.True,
                "Badge giỏ hàng phải được xóa sạch sau khi đặt hàng thành công.");
        });

        // Chụp ảnh minh chứng cho bộ test đầu tiên để phục vụ báo cáo README.
        if (testCase.CaseName == "TC01_SingleItem_VN_Diacritics")
        {
            CaptureScreenshot("01_checkout_complete_TC01");
        }

        // Bước 7: Bấm Back Home quay về /inventory.html an toàn
        LogStep("Bấm Back Home và xác minh quay về /inventory.html");
        var returnedInventoryPage = completePage.ClickBackHome();

        Assert.Multiple(() =>
        {
            Assert.That(returnedInventoryPage.CurrentUrl, Does.Contain("/inventory.html"),
                "Sau khi bấm Back Home phải quay về /inventory.html.");
            Assert.That(returnedInventoryPage.GetPageTitle(), Is.EqualTo("Products"),
                "Tiêu đề trang sau khi Back Home phải là 'Products'.");
            Assert.That(returnedInventoryPage.IsCartBadgeCleared(), Is.True,
                "Badge giỏ hàng vẫn phải trống sau khi quay về /inventory.html.");
        });

        if (testCase.CaseName == "TC01_SingleItem_VN_Diacritics")
        {
            CaptureScreenshot("02_back_home_inventory_TC01");
        }
    }
}
