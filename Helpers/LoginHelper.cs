using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightDemo.Helpers
{
    public static class LoginHelper
    {
        public static async Task LoginAsync(IPage page, string MSISDN, string Pin)
        {
            await page.GetByRole(AriaRole.Img, new() { Name = "Logo", Exact = true }).ClickAsync();
            await page.GetByText("Uganda").ClickAsync();
            await page.GetByRole(AriaRole.Textbox).ClickAsync();
            await page.GetByRole(AriaRole.Textbox).FillAsync(MSISDN);
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await page.Locator("input").First.ClickAsync();
            await page.Locator("input").First.FillAsync("1");
            await page.Locator("input:nth-child(2)").FillAsync("1");
            await page.Locator("input:nth-child(3)").FillAsync("1");
            await page.Locator("input:nth-child(4)").FillAsync("1");
            await page.Locator("input:nth-child(5)").FillAsync("1");
            await page.Locator("input:nth-child(6)").FillAsync("1");
            await page.GetByRole(AriaRole.Button, new() { Name = "VERIFY" }).ClickAsync();
            await Task.Delay(1000);
            await page.GetByRole(AriaRole.Textbox).FillAsync(Pin);
            await page.GetByRole(AriaRole.Checkbox).CheckAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "CONTINUE" }).ClickAsync();
            await Task.Delay(1000);
            await page.GetByRole(AriaRole.Textbox).First.ClickAsync();
            await page.GetByRole(AriaRole.Textbox).First.FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(1).FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(2).FillAsync("1");
            await page.GetByRole(AriaRole.Textbox).Nth(3).FillAsync("1");
            await page.GetByRole(AriaRole.Button, new() { Name = "VERIFY" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "DONE" }).ClickAsync();
        }
    }
}