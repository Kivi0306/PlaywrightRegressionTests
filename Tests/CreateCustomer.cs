using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightDemo.TestBase;

namespace PlaywrightDemo.Tests
{
    [TestFixture]
    internal class CreateCustomer : PlaywrightTestBase
    {
        [Test]
        public async Task GivenNewCustomer_WhenTryingToAddCustomer_ThenCustomerAddedSuccessfully()
        {
            // Arrange
            await Helpers.LoginHelper.LoginAsync(page, "779999945", "19910");

            // Act
            await page.GetByRole(AriaRole.Button, new() { Name = "imgActive Get Paid" }).ClickAsync();
            await page.GetByText("Create Invoice").ClickAsync();
            await page.GetByRole(AriaRole.Tab, new() { Name = "CUSTOMERS" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Add New Customer" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).Nth(1).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).Nth(1).FillAsync("testguy");
            await page.Locator("input[type=\"text\"]").ClickAsync();
            await page.Locator("input[type=\"text\"]").FillAsync("111111111");
            await page.GetByRole(AriaRole.Button, new() { Name = "ADD CUSTOMER" }).ClickAsync();
            await Task.Delay(1000);

            // Assert
            await Assertions.Expect(page.Locator("#root")).ToContainTextAsync("Success!");
            await Assertions.Expect(page.Locator("label")).ToContainTextAsync("New customer successfully added.");

            //Delete entry
            await page.GetByRole(AriaRole.Button, new() { Name = "CREATE INVOICE" }).ClickAsync();
            await page.GetByRole(AriaRole.Tab, new() { Name = "CUSTOMERS" }).ClickAsync();
            await page.GetByRole(AriaRole.Row, new() { Name = "testguy + 256 11 111 1111" }).GetByRole(AriaRole.Button).Nth(1).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "DELETE", Exact = true }).ClickAsync();
        }

        [Test]
        public async Task GivenExistingCustomer_WhenTryingToAddCustomer_ThenErrorMessageThrown()
        {
            // Arrange
            await Helpers.LoginHelper.LoginAsync(page, "779999945", "19910");

            // Act
            await page.GetByRole(AriaRole.Button, new() { Name = "imgActive Get Paid" }).ClickAsync();
            await page.GetByText("Create Invoice").ClickAsync();
            await page.GetByRole(AriaRole.Tab, new() { Name = "CUSTOMERS" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Add New Customer" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).Nth(1).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).Nth(1).FillAsync("testguy");
            await page.Locator("input[type=\"text\"]").ClickAsync();
            await page.Locator("input[type=\"text\"]").FillAsync("0779999852");
            await page.GetByRole(AriaRole.Button, new() { Name = "ADD CUSTOMER" }).ClickAsync();
            await Task.Delay(1000);

            // Assert
            await Assertions.Expect(page.GetByText("New customer could not be")).ToBeVisibleAsync();
            await Assertions.Expect(page.Locator("label")).ToContainTextAsync("New customer could not be added. Please try again.");
        }


    }
}
