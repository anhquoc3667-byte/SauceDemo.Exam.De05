using OpenQA.Selenium;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Page Object cho trang Nhập thông tin khách hàng (/checkout-step-one.html).
/// </summary>
public class CheckoutStepOnePage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _firstNameInput = By.CssSelector("[data-test='firstName']");
    private readonly By _lastNameInput = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCodeInput = By.CssSelector("[data-test='postalCode']");
    private readonly By _continueButton = By.CssSelector("[data-test='continue']");
    private readonly By _cancelButton = By.CssSelector("[data-test='cancel']");
    private readonly By _errorBanner = By.CssSelector("[data-test='error']");

    public CheckoutStepOnePage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public CheckoutStepOnePage WaitForPageLoaded()
    {
        WaitUrlContains("checkout-step-one.html");
        WaitVisible(_pageTitle);
        WaitVisible(_firstNameInput);
        return this;
    }

    public CheckoutStepOnePage FillCustomerInfo(string firstName, string lastName, string postalCode)
    {
        Type(_firstNameInput, firstName);
        Type(_lastNameInput, lastName);
        Type(_postalCodeInput, postalCode);
        return this;
    }

    public CheckoutStepTwoPage Continue()
    {
        Click(_continueButton);
        var stepTwoPage = new CheckoutStepTwoPage(Driver, TimeoutSeconds);
        stepTwoPage.WaitForPageLoaded();
        return stepTwoPage;
    }

    public CheckoutStepTwoPage FillAndContinue(string firstName, string lastName, string postalCode)
    {
        FillCustomerInfo(firstName, lastName, postalCode);
        return Continue();
    }

    public CartPage Cancel()
    {
        Click(_cancelButton);
        var cartPage = new CartPage(Driver, TimeoutSeconds);
        cartPage.WaitForPageLoaded();
        return cartPage;
    }

    public string GetErrorMessage() => GetText(_errorBanner);
}
