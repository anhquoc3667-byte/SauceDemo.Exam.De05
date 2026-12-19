namespace SauceDemo.Exam.De05.TestData;

/// <summary>
/// Model ánh xạ từng bộ dữ liệu kiểm thử từ TestData/checkout_e2e_cases.json.
/// </summary>
public class CheckoutCase
{
    public string CaseName { get; set; } = string.Empty;
    public List<string> Items { get; set; } = new();
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;

    public override string ToString() => CaseName;
}
