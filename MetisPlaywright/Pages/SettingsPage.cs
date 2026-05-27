using MetisPlaywright.Utils;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace MetisPlaywright.Pages
{
    public class SettingsPage : BasePage
    {
        public SettingsPage(IPage page) : base(page) { }

        private ILocator PageTitle => Page.Locator("//h1").First;

        public async Task GetSettingsPage()
        {
            await Page.GotoAsync(Config.BaseUrl + "/settings");
            await PageTitle.WaitForAsync();
        }

        public async Task<string> GetPageTitle()
        {
            await PageTitle.WaitForAsync();
            return (await PageTitle.TextContentAsync()) ?? string.Empty;
        }
    }
}
