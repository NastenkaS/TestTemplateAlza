using UI.Template.Components.Containers;
using UI.Template.Data;
using UI.Template.Models;
using UI.Template.Pages;

namespace UI.Template.Tests;

[TestFixture]
public class AdminProductTest : BaseTest
{
    private const decimal ProductPrice = 50.5m;
    private const int ProductStock = 5;
    private const string ProductImage = "Camera 2";
    private const string ProductDescription = "Camera";

    [Test]
    public void AddAndVerifyNewProductTest()
    {
        //** STEP 1 ***/
        // Open the e-shop and navigate to Admin
        HomePage homePage = new HomePage();
        homePage.Open();

        AdminPage adminPage = homePage.Header.OpenAdminPage();
        adminPage.WaitForReady();

        //** STEP 2 ***/
        // Add new product via the modal form
        EditProductContainer editProduct = adminPage.OpenAddNewProductContainer();

        Assert.Multiple(() =>
        {
            Assert.That(editProduct.SetName(TestData.AdminNewProduct.ProductName), Is.True,
                "Product name was not set correctly");
            Assert.That(editProduct.SelectCategory(TestData.AdminNewProduct.ProductCategory), Is.True,
                "Category was not selected correctly");
            Assert.That(editProduct.SetPrice(ProductPrice), Is.True,
                "Price was not set correctly");
            Assert.That(editProduct.SetStock(ProductStock), Is.True,
                "Stock was not set correctly");
            Assert.That(editProduct.SelectImage(ProductImage), Is.True,
                "Image was not selected correctly");
            Assert.That(editProduct.SetDescription(ProductDescription), Is.True,
                "Description was not set correctly");
        });

        editProduct.SaveChanges();

        //** STEP 3 ***/
        // Verify the product was added in the admin grid
        Assert.That(adminPage.TryGetProductCardByName(TestData.AdminNewProduct.ProductName, out _), Is.True,
            $"Product '{TestData.AdminNewProduct.ProductName}' was not found in the admin product grid after creation");

        //** STEP 4 ***/
        // Navigate back to the e-shop
        homePage = adminPage.GoToEshopHome();
        homePage.WaitForReady();

        //** STEP 5 ***/
        // Open the product detail in the Cameras category
        ProductDetailPage productDetail = homePage.OpenProductByNameFromCategory(
            TestData.AdminNewProduct.ProductCategory,
            TestData.AdminNewProduct.ProductName);
        productDetail.WaitForReady();

        //** STEP 6 ***/
        // Verify the product details match what was entered in admin
        Product expectedProduct = new Product(TestData.AdminNewProduct.ProductName, ProductPrice, ProductStock);
        Product actualProduct = productDetail.ProductInfoForm.ToProductModel();

        List<string> diffs = actualProduct.GetDifferences(expectedProduct).ToList();
        Assert.That(diffs, Is.Empty,
            $"Product detail page does not match expected values: {string.Join("; ", diffs)}");
    }
}
