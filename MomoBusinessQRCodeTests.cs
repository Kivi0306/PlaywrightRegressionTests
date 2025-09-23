using Microsoft.Playwright;
using NUnit.Framework;

namespace PlaywrightDemo
{
    [TestFixture]
    public class MomoBusinessQRCodeTests
    {
        private IPlaywright _playwright;
        private IBrowser _browser;
        private IBrowserContext _context;
        private IPage page;

        [SetUp]
        public async Task SetUp()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
            _context = await _browser.NewContextAsync();
            page = await _context.NewPageAsync();
            await page.GotoAsync("");
        }

        [TearDown]
        public async Task TearDown()
        {
            await _context.ClearCookiesAsync();
            await _context.CloseAsync();
            await _browser.CloseAsync();
            _playwright.Dispose();
        }
        //Only use high level funtional test cases 

        [Test]
        public async Task MomoBusinessQRCodePosterTest()
        {
            await page.Locator(".MuiInputBase-root").ClickAsync();
            await page.GetByText("Ghana").ClickAsync();
            await page.GetByRole(AriaRole.Textbox).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).FillAsync("");
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await page.Locator("input").First.ClickAsync();
            await page.Locator("input").First.FillAsync("1");
            await page.Locator("input:nth-child(2)").FillAsync("1");
            await page.Locator("input:nth-child(3)").FillAsync("1");
            await page.Locator("input:nth-child(4)").FillAsync("1");
            await page.Locator("input:nth-child(5)").FillAsync("1");
            await page.Locator("input:nth-child(6)").FillAsync("1");
            await page.GetByRole(AriaRole.Button, new() { Name = "VERIFY" }).ClickAsync();
            await Task.Delay(5000);
            await page.GetByRole(AriaRole.Textbox).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).FillAsync("1010");
            await page.GetByRole(AriaRole.Checkbox).CheckAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).First.ClickAsync();
            await page.GetByRole(AriaRole.Textbox).First.FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(1).FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(2).FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(3).FillAsync("1");
            await page.GetByRole(AriaRole.Button, new() { Name = "VERIFY" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "DONE" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "imgActive Get Paid" }).ClickAsync();
            await page.GetByText("Paper size: A5Layout:").ClickAsync();
        }

        [Test]
        public async Task MomoBusinessQRCodeStickerTest()
        {
            await page.GotoAsync("https://momobizuat.momo.africa/momo4business-web-3-3-x/");
            await page.GetByRole(AriaRole.Textbox).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).FillAsync("");
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await page.Locator("input").First.ClickAsync();
            await page.Locator("input").First.FillAsync("1");
            await page.Locator("input:nth-child(2)").FillAsync("1");
            await page.Locator("input:nth-child(3)").FillAsync("1");
            await page.Locator("input:nth-child(4)").FillAsync("1");
            await page.Locator("input:nth-child(5)").FillAsync("1");
            await page.Locator("input:nth-child(6)").FillAsync("1");
            await page.GetByRole(AriaRole.Button, new() { Name = "VERIFY" }).ClickAsync();
            await Task.Delay(5000);
            await page.GetByRole(AriaRole.Textbox).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).FillAsync("1010");
            await page.GetByRole(AriaRole.Checkbox).CheckAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).First.ClickAsync();
            await Task.Delay(5000);
            await page.GetByRole(AriaRole.Textbox).First.FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(1).FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(2).FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(3).FillAsync("1");
            await page.GetByRole(AriaRole.Button, new() { Name = "VERIFY" }).ClickAsync();
            await Task.Delay(5000);
            await page.GetByRole(AriaRole.Button, new() { Name = "DONE" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "imgActive Get Paid" }).ClickAsync();
            await page.GetByText("Cynthia Test 5Merchant ID:613026QR Code StickerThe QR is designed to be used as").ClickAsync();
        }

        [Test]
        public async Task MomoBusinessAddCustomerTest()
        {
            await page.GotoAsync("");
            await page.GetByRole(AriaRole.Textbox).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).FillAsync("");
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await page.Locator("input").First.ClickAsync();
            await page.Locator("input").First.FillAsync("1");
            await page.Locator("input:nth-child(2)").FillAsync("1");
            await page.Locator("input:nth-child(3)").FillAsync("1");
            await page.Locator("input:nth-child(4)").FillAsync("1");
            await page.Locator("input:nth-child(5)").FillAsync("1");
            await page.Locator("input:nth-child(6)").FillAsync("1");
            await page.GetByRole(AriaRole.Button, new() { Name = "VERIFY" }).ClickAsync();
            await Task.Delay(5000);
            await page.GetByRole(AriaRole.Textbox).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).FillAsync("1010");
            await page.GetByRole(AriaRole.Checkbox).CheckAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).First.ClickAsync();
            await Task.Delay(5000);
            await page.GetByRole(AriaRole.Textbox).First.FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(1).FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(2).FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(3).FillAsync("1");
            await page.GetByRole(AriaRole.Button, new() { Name = "VERIFY" }).ClickAsync();
            await Task.Delay(5000);
            await page.GetByRole(AriaRole.Button, new() { Name = "DONE" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "imgActive Get Paid" }).ClickAsync();
            await page.GetByText("Create Invoice").ClickAsync();
            await page.GetByRole(AriaRole.Tab, new() { Name = "CUSTOMERS" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Add New Customer" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).Nth(1).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).Nth(1).FillAsync("test");
            await page.Locator("input[type=\"text\"]").ClickAsync();
            await page.Locator("input[type=\"text\"]").FillAsync("4561322313");
        }

        [Test]
        public async Task TestCreateCustomerFail()
        {
            await page.GotoAsync("");
            await page.GetByRole(AriaRole.Textbox).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).FillAsync("");
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await page.Locator("input").First.ClickAsync();
            await page.Locator("input").First.FillAsync("1");
            await page.Locator("input:nth-child(2)").FillAsync("1");
            await page.Locator("input:nth-child(3)").FillAsync("1");
            await page.Locator("input:nth-child(4)").FillAsync("1");
            await page.Locator("input:nth-child(5)").FillAsync("1");
            await page.Locator("input:nth-child(6)").FillAsync("1");
            await Task.Delay(5000);
            await page.GetByRole(AriaRole.Button, new() { Name = "VERIFY" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).ClickAsync();
            await Task.Delay(5000);
            await page.GetByRole(AriaRole.Textbox).FillAsync("1010");
            await page.GetByRole(AriaRole.Checkbox).CheckAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).First.ClickAsync();
            await page.GetByRole(AriaRole.Textbox).First.FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(1).FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(2).FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(3).FillAsync("1");
            await Task.Delay(5000);
            await page.GetByRole(AriaRole.Button, new() { Name = "VERIFY" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "DONE" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "imgActive Get Paid" }).ClickAsync();
            await page.GetByText("Create Invoice").ClickAsync();
            await page.GetByRole(AriaRole.Tab, new() { Name = "CUSTOMERS" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Add New Customer" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).Nth(1).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).Nth(1).FillAsync("test");
            await page.Locator("input[type=\"text\"]").ClickAsync();
            await page.Locator("input[type=\"text\"]").FillAsync("");
            await page.GetByRole(AriaRole.Button, new() { Name = "ADD CUSTOMER" }).ClickAsync();
            await page.Locator("input[type=\"text\"]").ClickAsync();
            await page.GetByText("This user is not-linked with").ClickAsync();
        }
    }
}
