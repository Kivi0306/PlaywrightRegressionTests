using Microsoft.Playwright;
using NUnit.Framework;

namespace PlaywrightDemo.TestBase
{
    public abstract class PlaywrightTestBase
    {
        protected IPlaywright _playwright;
        protected IBrowser _browser;
        protected IBrowserContext _context;
        protected IPage page;

        [SetUp]
        public virtual async Task SetUp()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
            _context = await _browser.NewContextAsync();
            page = await _context.NewPageAsync();
            await page.GotoAsync("https://momobizuat.momo.africa/momo4business-web-3-3-x/");
        }

        [TearDown]
        public virtual async Task TearDown()
        {
            await _context.ClearCookiesAsync();
            await _context.CloseAsync();
            await _browser.CloseAsync();
            _playwright.Dispose();
        }
    }
}