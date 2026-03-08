using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UI.Template.Components.Basic;
using UI.Template.Framework.Configurations;

namespace UI.Template.Pages;

// The confirmation renders in-place at /checkout (Angular SPA, no URL change).
public class OrderConfirmationPage() : BasePage("/checkout")
{
    private readonly Simple ConfirmationContainer = new(By.XPath("//*[@class='order-confirmation']"));
    private readonly Simple TotalPriceElement = new(By.XPath("//*[@ko-id='order-total-value']"));
    private readonly Simple PaymentMethodElement = new(By.XPath("//*[@ko-id='order-paymentMethod']"));

    /// <inheritdoc/>
    public override bool IsReady()
    {
        return base.IsReady() && ConfirmationContainer.IsDisplayed();
    }

    /// <inheritdoc/>
    public override void WaitForReady()
    {
        var wait = new WebDriverWait(WebDriver, TimeSpan.FromSeconds(TestConfiguration.PageElementTimeout));
        wait.Until(_ => ConfirmationContainer.IsDisplayed());
    }

    /// <summary>
    /// Gets the total price from the order summary.
    /// </summary>
    public decimal GetTotalPrice()
    {
        string text = TotalPriceElement.GetText();
        string cleaned = text.Replace("$", "").Replace(",-", "").Trim();
        return decimal.Parse(cleaned, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Gets the payment method text from the order confirmation.
    /// </summary>
    public string GetPaymentMethod()
    {
        return PaymentMethodElement.GetText().Trim();
    }
}
