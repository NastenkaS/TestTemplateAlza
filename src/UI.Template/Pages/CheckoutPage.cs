using OpenQA.Selenium;
using UI.Template.Components.Basic;
using UI.Template.Framework.Extensions;

namespace UI.Template.Pages;

public class CheckoutPage() : BasePage("/checkout")
{
    private TextInput FirstNameInput => new(By.XPath("//*[@id='firstName']"));
    private TextInput LastNameInput => new(By.XPath("//*[@id='lastName']"));
    private TextInput StreetInput => new(By.XPath("//*[@id='street']"));
    private TextInput ZipCodeInput => new(By.XPath("//*[@id='zipCode']"));
    private TextInput EmailInput => new(By.XPath("//*[@id='email']"));
    private TextInput PhoneInput => new(By.XPath("//*[@id='phoneNumber']"));
    private readonly DropDownList PaymentMethodSelect = new(By.XPath("//*[@id='paymentMethod']"));
    private readonly Button PlaceOrderButton = new(By.XPath("//button[@class='pay-button']"));

    /// <inheritdoc/>
    public override bool IsReady()
    {
        return base.IsReady() && FirstNameInput.IsDisplayed();
    }

    /// <summary>
    /// Fills in the customer first name.
    /// </summary>
    public bool FillFirstName(string value)
    {
        FirstNameInput.Clear();
        FirstNameInput.SendKeys(value);
        return FirstNameInput.GetValue().Equals(value, StringComparison.Ordinal);
    }

    /// <summary>
    /// Fills in the customer last name.
    /// </summary>
    public bool FillLastName(string value)
    {
        LastNameInput.Clear();
        LastNameInput.SendKeys(value);
        return LastNameInput.GetValue().Equals(value, StringComparison.Ordinal);
    }

    /// <summary>
    /// Fills in the delivery street address.
    /// </summary>
    public bool FillStreet(string value)
    {
        StreetInput.Clear();
        StreetInput.SendKeys(value);
        return StreetInput.GetValue().Equals(value, StringComparison.Ordinal);
    }

    /// <summary>
    /// Fills in the delivery ZIP code.
    /// </summary>
    public bool FillZipCode(string value)
    {
        ZipCodeInput.Clear();
        ZipCodeInput.SendKeys(value);
        return ZipCodeInput.GetValue().Equals(value, StringComparison.Ordinal);
    }

    /// <summary>
    /// Fills in the customer email.
    /// </summary>
    public bool FillEmail(string value)
    {
        EmailInput.Clear();
        EmailInput.SendKeys(value);
        return EmailInput.GetValue().Equals(value, StringComparison.Ordinal);
    }

    /// <summary>
    /// Fills in the customer phone number.
    /// </summary>
    public bool FillPhone(string value)
    {
        PhoneInput.Clear();
        PhoneInput.SendKeys(value);
        return PhoneInput.GetValue().Equals(value, StringComparison.Ordinal);
    }

    /// <summary>
    /// Selects PayPal as the payment method.
    /// </summary>
    public void SelectPayPal()
    {
        PaymentMethodSelect.SelectByValue("paypal");
    }

    /// <summary>
    /// Submits the checkout form. The confirmation renders in-place without URL change.
    /// </summary>
    public OrderConfirmationPage PlaceOrder()
    {
        PlaceOrderButton.Click();
        return new OrderConfirmationPage();
    }
}
