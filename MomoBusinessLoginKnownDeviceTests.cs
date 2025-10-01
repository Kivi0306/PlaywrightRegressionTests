using Microsoft.Playwright;
using NUnit.Framework;
using System.Text.RegularExpressions;

namespace PlaywrightDemo
{
    [TestFixture]
    [SingleThreaded]
    public class MomoBusinessLoginKnownDeviceTests
    {
        protected IPlaywright _playwright;
        protected IBrowser _browser;
        protected IBrowserContext _context;
        protected IPage page;

        [OneTimeSetUp]
        public virtual async Task SetUp()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
            _context = await _browser.NewContextAsync();
            page = await _context.NewPageAsync();
            await page.GotoAsync("https://momobizuat.momo.africa/momo4business-web-3-3-x/");
        }

        [Test, Order(3)]
        public async Task EnsureExistingUserCanLoginSuccessfully()
        {
            await CreateIntialLogin();
            await Task.Delay(2000);
            await page.GetByRole(AriaRole.Textbox).FillAsync("11111");
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await Task.Delay(5000);
            await page.Locator("div").Filter(new() { HasTextRegex = new Regex("^Logout$") }).First.IsVisibleAsync();
        }

        [Test, Order(1)]
        public async Task EnsureEnglishLanguageSelectionisVisible()
        {
            await page.GotoAsync("https://momobizdev.momo.africa/momo4business-web-bj-core/");
            await page.GetByRole(AriaRole.Img, new() { Name = "Logo", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Option, new() { Name = "Benin Benin" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Français" }).ClickAsync();
            await page.GetByText("Anglais").IsVisibleAsync();
        }

        [Test, Order(2)]
        public async Task EnsureFrenchLanguageSelectionisVisible()
        {
            await page.GotoAsync("https://momobizdev.momo.africa/momo4business-web-bj-core/");
            await page.GetByRole(AriaRole.Img, new() { Name = "Logo", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Option, new() { Name = "Benin Benin" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Français" }).IsVisibleAsync();
        }

        public async Task CreateIntialLogin()
        {
            await page.GotoAsync("https://momobizdev.momo.africa/momo4business-web-bj-core/");
            await page.GetByRole(AriaRole.Img, new() { Name = "Logo", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Option, new() { Name = "Benin Benin" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Français" }).ClickAsync();
            await page.GetByText("Anglais").ClickAsync();
            await page.GetByRole(AriaRole.Textbox).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).FillAsync("0169033293");
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await Task.Delay(2000);
            await page.Locator("input").First.ClickAsync();
            await page.Locator("input").First.FillAsync("1");
            await page.Locator("input:nth-child(2)").FillAsync("1");
            await page.Locator("input:nth-child(3)").FillAsync("1");
            await page.Locator("input:nth-child(4)").FillAsync("1");
            await page.Locator("input:nth-child(5)").FillAsync("1");
            await page.Locator("input:nth-child(6)").FillAsync("1");
            await page.GetByRole(AriaRole.Button, new() { Name = "VERIFY" }).ClickAsync();
            await Task.Delay(2000);
            await page.GetByRole(AriaRole.Textbox).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).FillAsync("11111");
            await page.GetByRole(AriaRole.Checkbox).CheckAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await Task.Delay(2000);
            await page.Locator("div").Filter(new() { HasTextRegex = new Regex("^Logout$") }).First.ClickAsync();
        }

        [OneTimeTearDown]
        public virtual async Task TearDown()
        {
            await _context.ClearCookiesAsync();
            await _context.CloseAsync();
            await _browser.CloseAsync();
            _playwright.Dispose();
        }
    }
}
