# BÁO CÁO THẨM ĐỊNH AI (Câu 5 / Y7) — ĐỀ 05: Kiểm thử Luồng Thanh toán E2E Hoàn chỉnh (Checkout Happy Path)

- **Nhóm:** Nhóm Đề 05 — Nguyễn Hoàng Quốc Anh (`TB02232`), Lê Quốc Bảo (`TB02213`), Mai Anh Tuấn (`TB02350`), Bùi Kiến Quốc (`TB02343`)
- **Thành viên phụ trách chính (M4):** Bùi Kiến Quốc (`TB02343`)
- **Hệ thống kiểm thử thực tế:** `https://www.saucedemo.com/`
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator, thông điệp và assertion đều đã được đối chiếu trực tiếp trên trang thật `https://www.saucedemo.com/` và chạy thật bằng Selenium + Chrome Headless.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case

```text
Bạn là QA Automation Engineer chuyên về Selenium WebDriver (.NET 8, NUnit 4, Page Object Model).
Hãy thiết kế bộ test case kiểm thử luồng thanh toán E2E hoàn chỉnh (Checkout Happy Path) cho website https://www.saucedemo.com/ với tài khoản standard_user.
Yêu cầu:
- Bao gồm các trường hợp mua 1, 2, 3 sản phẩm và dữ liệu khách hàng đa dạng (có dấu tiếng Việt, ký tự gạch ngang, dấu nháy đơn, mã bưu điện ngắn và dài).
- Đề xuất cả test case Happy Path lẫn biên/ngoại lệ để nhóm thẩm định chọn lọc GIỮ / BỎ / SỬA.
- Ghi rõ tiền điều kiện, các bước thực hiện và kết quả mong đợi (URL, badge giỏ hàng, thông báo hoàn tất, Back Home).
```

---

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)

> *Đáp ứng yêu cầu: ghi rõ lý do loại/sửa ít nhất **3 test case** (bảng dưới có 8 test case: 3 GIỮ, 2 SỬA, 3 BỎ).*

| STT | Tên Test Case AI đề xuất | Quyết định (GIỮ / BỎ / SỬA) | Lý do thẩm định |
|-----|---------------------------|-----------------------------|----------------|
| 1 | Mua 1 sản phẩm (`sauce-labs-backpack`), họ tên tiếng Việt có dấu (`Minh Đức` / `Nguyễn`), mã bưu điện `700000` | **GIỮ** | Đúng phạm vi Happy Path của Đề 05, kiểm tra Unicode tiếng Việt và đầy đủ chuỗi URL `cart.html` → `checkout-step-one.html` → `checkout-step-two.html` → `checkout-complete.html`. Đã đưa vào `TC01_SingleItem_VN_Diacritics`. |
| 2 | Mua 2 sản phẩm có tên khách hàng chứa dấu gạch ngang (`Jean-Luc` / `Smith-Johnson`) và mã bưu điện ngắn (`1000`) | **GIỮ** | Kiểm tra thêm nhiều sản phẩm và dữ liệu đặc biệt đúng yêu cầu Câu 3. Đã đưa vào `TC02_TwoItems_HyphenatedName_ShortZip`. |
| 3 | Mua 3 sản phẩm gồm `bike-light`, `bolt-t-shirt`, `fleece-jacket` với mã bưu điện có dấu gạch ngang | **GIỮ** | Đáp ứng tổ hợp 3 sản phẩm, đồng thời giúp xác minh công thức tính tiền `Total = Item total + Tax` ở bước 2. Đã đưa vào `TC03_ThreeItems_VN_HyphenZip`. |
| 4 | AI đề xuất assert thông báo `"Order placed successfully!"` sau khi bấm Finish | **SỬA** | **Sai nghiệp vụ thực tế.** Khi kiểm tra trực tiếp trên `saucedemo.com`, tiêu đề thực tế ở `[data-test='complete-header']` là `"Thank you for your order!"`. Đã sửa lại kỳ vọng assert. |
| 5 | AI đề xuất mua sản phẩm `"red-tshirt"` bằng locator `[data-test='add-to-cart-red-tshirt']` | **SỬA** | **Sai slug `data-test` thực tế.** Trên trang thật, sản phẩm áo đỏ có `data-test='add-to-cart-test.allthethings()-t-shirt-(red)'`. Đã sửa slug trong `TC04_SingleItem_RedTShirt_VN_Hyphen` và chạy xanh. |
| 6 | AI đề xuất nhập thông tin thẻ tín dụng / CVV và chọn cổng thanh toán PayPal ở bước 2 | **BỎ** | **AI bịa tính năng không tồn tại.** Trên `saucedemo.com`, bước `checkout-step-two.html` chỉ hiển thị cố định `SauceCard #31337` và `Free Pony Express Delivery!`, không có form nhập thẻ hay PayPal. |
| 7 | AI đề xuất kiểm tra email xác nhận đơn hàng được gửi tới hộp thư khách hàng | **BỎ** | **Ngoài phạm vi hệ thống kiểm thử.** SauceDemo là web mô phỏng thương mại điện tử, không có bước nhập email và không gửi email xác nhận thật. |
| 8 | AI đề xuất kiểm tra đơn hàng vừa mua trong trang `"Order History"` của tài khoản | **BỎ** | **Tính năng không tồn tại.** SauceDemo không có trang lịch sử đơn hàng; sau khi bấm `Back Home`, web đưa về `/inventory.html` và xóa sạch badge giỏ hàng. |

*(Ngoài ra, trong `TestData/checkout_e2e_cases.json` nhóm bổ sung thêm `TC05_TwoItems_ShortPostal_Apostrophe` và `TC06_ThreeItems_VN_LongPostal` để đủ **6 bộ dữ liệu JSON** phủ hết 6 sản phẩm của SauceDemo.)*

---

## 3. Biên bản Bắt lỗi AI (Đối chiếu `Tests/AI_Generated_Draft.cs`)

| STT | Loại lỗi | Đoạn code AI viết sai | Giải thích vì sao sai & Cách phát hiện trên trang thật | Cách nhóm đã sửa |
|-----|----------|-----------------------|--------------------------------------------------------|------------------|
| 1 | **Bịa locator** | `driver.FindElement(By.Id("finish-btn")).Click();` | Không tồn tại phần tử nào có `id="finish-btn"` trên trang `checkout-step-two.html`. Kiểm tra DOM/DevTools và chạy thật xác nhận nút Finish dùng `data-test="finish"` (`id="finish"`). | Chuyển locator vào field `private readonly By _finishButton = By.CssSelector("[data-test='finish']");` trong `Pages/CheckoutStepTwoPage.cs` và gọi `stepTwoPage.FinishOrder()`. |
| 2 | **Dùng chờ cứng (`Thread.Sleep`)** | `Thread.Sleep(2000);` | Chờ cứng gây chậm test khi trang tải nhanh và dễ lỗi (flaky) khi mạng chậm. Vi phạm tiêu chí Câu 2 của đề bài. | Xóa bỏ hoàn toàn lệnh chờ cứng; thay bằng `WebDriverWait` trong `BasePage.cs` (`WaitUrlContains`, `WaitVisible`, `WaitClickable`, `WaitInvisible`). |
| 3 | **Assert sai nghiệp vụ** | `Assert.That(header, Is.EqualTo("Order placed successfully!"));` | Trang thật `checkout-complete.html` hiển thị tiêu đề `"Thank you for your order!"` (đã chụp minh chứng tại `screenshots/03_ai_draft_refactored_complete.png`). | Sửa assertion thành `Assert.That(completePage.GetCompleteHeader(), Is.EqualTo("Thank you for your order!"));`, đồng thời kiểm tra thêm URL và badge giỏ hàng đã xóa sạch. |
| 4 | **Vi phạm POM & thiếu cấu trúc NUnit** | Hàm `public void FinishOrder_AIDraft(IWebDriver driver)` không có `[Test]`, không kế thừa `BaseTest`, gọi thẳng `driver.FindElement(...)` | NUnit Test Explorer không phát hiện được phương thức test; không dùng chung cấu hình `appsettings.json`, logging hay chụp ảnh khi fail; file Test dính trực tiếp locator. | Chuyển lớp `AI_Generated_CheckoutE2EDraft` thành `[TestFixture]`, `[Parallelizable(ParallelScope.Fixtures)]`, kế thừa `BaseTest`, thêm `[Test]`, dùng hoàn toàn Page Objects và verify cả nút `Back Home` quay về `/inventory.html`. |

> **Quan sát thêm trên trang thật (2026):** Trên màn hình `checkout-complete.html` thực tế hiện có thêm nút `Generate PDF order` bên cạnh `Back Home`. Nhóm giữ phạm vi đúng đề bài (kiểm tra thông báo hoàn tất, badge giỏ hàng trống và bấm `Back Home`).

---

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra

- [x] 1. Không còn `Thread.Sleep` thực thi trong toàn bộ dự án (đã rà soát bằng script PowerShell `Select-String`).
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại và hoạt động thực tế trên `saucedemo.com` (ưu tiên `data-test`).
- [x] 3. Đúng chuẩn Page Object Model (toàn bộ locator để `private` trong `Pages/*.cs`, các file `Tests/*.cs` không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (`URL` cả 4 bước, số lượng sản phẩm, tổng tiền `Subtotal + Tax = Total`, `"Thank you for your order!"`, badge giỏ hàng sạch, `Back Home` về `/inventory.html`).
- [x] 5. Không hardcode URL / credentials / dữ liệu test (đã tách ra `appsettings.json` có hỗ trợ override biến môi trường và `TestData/checkout_e2e_cases.json`).
- [x] 6. Chạy xanh ổn định **3 lần liên tiếp** ở chế độ Chrome Headless cục bộ (xem file `.trx` trong `TestResults/` và ảnh minh chứng trong `screenshots/`). *(Riêng lần chạy xanh trên GitHub Actions cần nhóm push code lên repo Public để kích hoạt CI.)*
