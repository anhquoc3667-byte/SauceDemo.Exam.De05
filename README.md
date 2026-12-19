# SauceDemo.Exam.De05 — Đề 05: Kiểm thử Luồng Thanh toán E2E Hoàn chỉnh (Checkout Happy Path)

[![Automated Tests CI](https://github.com/anhquoc3667-byte/SauceDemo.Exam.De05/actions/workflows/tests.yml/badge.svg)](https://github.com/anhquoc3667-byte/SauceDemo.Exam.De05/actions/workflows/tests.yml)

> **Lưu ý khi nộp bài:** Sau khi push dự án lên GitHub Public, hãy thay `anhquoc3667-byte/SauceDemo.Exam.De05` ở dòng badge phía trên bằng tên tài khoản/tổ chức và tên repository thật của nhóm.

---

## 1. Giới thiệu
- **Môn học:** Kiểm thử nâng cao cùng AI (.NET) — FPT Polytechnic
- **Mã đề / Chủ đề:** `DE-05` — Kiểm thử Luồng Thanh toán E2E Hoàn chỉnh (Checkout Happy Path)
- **Hệ thống kiểm thử:** `https://www.saucedemo.com/`
- **Báo cáo thẩm định AI:** Xem chi tiết tại [AI_Audit_Report.md](./AI_Audit_Report.md)

### Danh sách thành viên nhóm (4 người)
| Vai trò | Họ và tên | MSSV | Nhánh Git | Phần việc chính |
|---|---|---|---|---|
| Thành viên 1 (Architect / POM) | Nguyễn Hoàng Quốc Anh | `TB02232` | `feat/member1-pom` | Thiết kế `BasePage` và các lớp Page Object (`Login`, `Inventory`, `Cart`, `CheckoutStepOne`, `CheckoutStepTwo`, `CheckoutComplete`) |
| Thành viên 2 (Automation & Explicit Wait) | Lê Quốc Bảo | `TB02213` | `feat/member2-e2e-wait` | Tái cấu trúc `LegacyCheckoutE2ETests.cs`, xóa toàn bộ `Thread.Sleep`, xác minh URL/badge/Back Home |
| Thành viên 3 (Data-Driven, Parallel & Report) | Mai Anh Tuấn | `TB02350` | `feat/member3-data-parallel` | `appsettings.json`, `TestSettings.cs`, 6 bộ dữ liệu JSON, `BaseTest.cs` (parallel, logging, chụp ảnh lỗi, `.trx`) |
| Thành viên 4 (AI Audit, Git PR, CI/CD & Docs) | Bùi Kiến Quốc | `TB02343` | `feat/member4-ai-ci-docs` | Sửa `AI_Generated_Draft.cs`, hoàn thiện `AI_Audit_Report.md`, `tests.yml`, `README.md` |

---

## 2. Công nghệ sử dụng
- **.NET 8 / C#** (`SauceDemo.Exam.De05.csproj`)
- **NUnit 4.2.2** + `NUnit3TestAdapter` + `NUnit.Analyzers`
- **Selenium WebDriver 4.25.0** + `WebDriverWait` (không dùng `Thread.Sleep`)
- **Microsoft.Extensions.Configuration** (đọc `appsettings.json` + ghi đè bằng biến môi trường)
- **GitHub Actions CI** (chạy tự động bằng Chrome Headless, xuất & upload artifact `.trx` và `screenshots/`)

---

## 3. Cấu trúc thư mục
```text
SauceDemo.Exam.De05/
├── .github/workflows/
│   └── tests.yml                     # CI/CD GitHub Actions (Chrome Headless + upload .trx)
├── Config/
│   └── TestSettings.cs               # Đọc cấu hình từ appsettings.json & env vars
├── Pages/                            # Page Object Model (locator private, dùng data-test)
│   ├── BasePage.cs
│   ├── LoginPage.cs
│   ├── InventoryPage.cs
│   ├── CartPage.cs
│   ├── CheckoutStepOnePage.cs
│   ├── CheckoutStepTwoPage.cs
│   └── CheckoutCompletePage.cs
├── TestData/
│   ├── CheckoutCase.cs               # Model ánh xạ JSON cho [TestCaseSource]
│   └── checkout_e2e_cases.json       # 6 test case đa dạng (1/2/3 sản phẩm, VN có dấu, gạch ngang, zip ngắn/dài)
├── Tests/
│   ├── BaseTest.cs                   # Khởi tạo driver, logging, chụp ảnh tự động khi FAIL
│   ├── LegacyCheckoutE2ETests.cs     # Bộ test E2E Data-Driven đã tái cấu trúc (chạy song song)
│   └── AI_Generated_Draft.cs         # Kịch bản đã thẩm định & sửa lỗi từ bản nháp AI
├── screenshots/                      # Ảnh minh chứng chạy xanh 3 lần & luồng hoàn tất
├── appsettings.json                  # Cấu hình chạy kiểm thử
├── AI_Audit_Report.md                # Báo cáo thẩm định & bắt lỗi AI
├── README.md                         # Hướng dẫn sử dụng & kết quả
└── SauceDemo.Exam.De05.csproj
```

---

## 4. Hướng dẫn chạy kiểm thử

### 4.1. Chạy thông thường (mở trình duyệt Chrome)
```bash
dotnet restore
dotnet build --configuration Release
dotnet test --no-build --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

### 4.2. Chạy chế độ Headless giống CI
**Windows PowerShell:**
```powershell
$env:HEADLESS = "true"
dotnet test --no-build --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

**Linux / macOS (Bash):**
```bash
HEADLESS=true dotnet test --no-build --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

> **Lưu ý nếu máy chỉ cài .NET 9 / .NET 10 SDK (không có runtime .NET 8):**
> - PowerShell: thêm `$env:DOTNET_ROLL_FORWARD = "Major"` trước khi chạy `dotnet test`.
> - Bash: `DOTNET_ROLL_FORWARD=Major HEADLESS=true dotnet test ...`

### 4.3. Các biến môi trường hỗ trợ ghi đè `appsettings.json`
| Biến môi trường | Mặc định trong `appsettings.json` | Mô tả |
|---|---|---|
| `HEADLESS` | `false` | `true` để chạy không mở giao diện trình duyệt |
| `BROWSER` | `Chrome` | Hỗ trợ `Chrome`, `Edge`, `Firefox` |
| `BASE_URL` | `https://www.saucedemo.com/` | Địa chỉ trang kiểm thử |
| `TIMEOUT_SECONDS` | `10` | Thời gian chờ tối đa của `WebDriverWait` |
| `WINDOW_SIZE` | `1920,1080` | Kích thước cửa sổ trình duyệt |
| `SAUCE_USERNAME` | `standard_user` | Tài khoản đăng nhập |
| `SAUCE_PASSWORD` | `secret_sauce` | Mật khẩu đăng nhập |

---

## 5. Kết quả & Ảnh minh họa

Đã chạy kiểm thử **3 lần liên tiếp ở chế độ Chrome Headless** trên trang thật `https://www.saucedemo.com/` (tổng **21/21 lượt test PASS, 0 FAIL**):
- **Lần 1 (`TestResults/run1.trx`):** Passed `7/7` — Thời gian `45.5s`
- **Lần 2 (`TestResults/run2.trx`):** Passed `7/7` — Thời gian `41.2s`
- **Lần 3 (`TestResults/run3.trx`):** Passed `7/7` — Thời gian `23.8s`

### Tổng hợp 3 lần chạy liên tiếp (từ `.trx`)
![Tổng hợp 3 lần chạy xanh liên tiếp](screenshots/04_three_consecutive_runs_summary.png)

### Màn hình hoàn tất đơn hàng (TC01)
![Checkout Complete TC01](screenshots/01_checkout_complete_TC01.png)

### Màn hình sau khi bấm Back Home quay về `/inventory.html`
![Back Home Inventory TC01](screenshots/02_back_home_inventory_TC01.png)

### Kịch bản AI Draft sau khi sửa lỗi và chạy xanh
![AI Draft Refactored Complete](screenshots/03_ai_draft_refactored_complete.png)

> Khi cần bổ sung thêm ảnh chụp GitHub Pull Request đã merge và GitHub Actions xanh sau khi push repo Public, hãy lưu vào thư mục `screenshots/` và chèn thêm vào mục này.
