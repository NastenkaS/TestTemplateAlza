using System.Globalization;
using UI.Template.Components;
using UI.Template.Data;
using UI.Template.Pages;

namespace UI.Template.Tests;

[TestFixture]
public class CheckoutTest : BaseTest
{
    private const string FirstName = "Jan";
    private const string LastName = "Novak";
    private const string Street = "Testovaci 123";
    private const string ZipCode = "11000";
    private const string Email = "jan.novak@test.cz";
    private const string Phone = "123456789";

    [Test]
    public void CheckoutWithPayPalTest()
    {
        //** STEP 1 ***/
        // Open the e-shop and navigate to the Cameras category
        HomePage homePage = new HomePage();
        homePage.Open();

        //** STEP 2 ***/
        // Find the product card in the Cameras category and add it to the basket
        if (!homePage.TryGetProductCardByNameFromCategory(TestData.CheckoutProduct.ProductCategory,
                                                          TestData.CheckoutProduct.ProductName,
                                                          out ProductCard productCard))
        {
            Assert.Fail($"Product '{TestData.CheckoutProduct.ProductName}' not found in category '{TestData.CheckoutProduct.ProductCategory}'.");
        }

        productCard.WaitForReady();
        decimal expectedPrice = productCard.GetPrice();

        productCard.AddToBasket();

        Assert.That(homePage.Header.GetBasketCount(), Is.EqualTo(1),
            "Basket count should be 1 after adding the product.");

        //** STEP 3 ***/
        // Open the basket and verify product name, price and quantity
        homePage.Header.OpenBasketContainer();

        Assert.That(homePage.Header.GetNthProduct(1, out string productName, out string productDetail), Is.True,
            "First product was not found in the basket.");

        Assert.That(productName, Is.EqualTo(TestData.CheckoutProduct.ProductName),
            "Product name in basket does not match expected.");

        Assert.That(productDetail, Does.Contain(expectedPrice.ToString("F2", CultureInfo.InvariantCulture)),
            "Product price detail in basket does not contain the expected price.");

        Assert.That(homePage.Header.GetNthProductQuantity(1), Is.EqualTo(1),
            "Product quantity in basket should be 1.");

        //** STEP 4 ***/
        // Proceed to checkout
        CheckoutPage checkoutPage = homePage.Header.OpenCheckout();
        checkoutPage.WaitForReady();

        //** STEP 5 ***/
        // Fill all required fields and select PayPal as payment method
        Assert.Multiple(() =>
        {
            Assert.That(checkoutPage.FillFirstName(FirstName), Is.True, "First name was not filled correctly.");
            Assert.That(checkoutPage.FillLastName(LastName), Is.True, "Last name was not filled correctly.");
            Assert.That(checkoutPage.FillStreet(Street), Is.True, "Street was not filled correctly.");
            Assert.That(checkoutPage.FillZipCode(ZipCode), Is.True, "ZIP code was not filled correctly.");
            Assert.That(checkoutPage.FillEmail(Email), Is.True, "Email was not filled correctly.");
            Assert.That(checkoutPage.FillPhone(Phone), Is.True, "Phone number was not filled correctly.");
        });

        checkoutPage.SelectPayPal();

        //** STEP 6 ***/
        // Place the order and verify the confirmation
        OrderConfirmationPage confirmation = checkoutPage.PlaceOrder();
        confirmation.WaitForReady();

        Assert.That(confirmation.GetTotalPrice(), Is.EqualTo(expectedPrice),
            "Order confirmation total price does not match expected.");

        Assert.That(confirmation.GetPaymentMethod(), Does.Contain("PayPal").IgnoreCase,
            "Order confirmation payment method should be PayPal.");
    }
}
