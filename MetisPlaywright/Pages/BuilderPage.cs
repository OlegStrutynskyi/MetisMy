using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Playwright;
using Neo4j.Driver;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;
using Config = MetisPlaywright.Utils.Config;

namespace MetisPlaywright.Pages
{
    public class BuilderPage : BasePage
    {
        public BuilderPage(IPage page) : base(page) { }

        private ILocator CreateNewContextBtn => Page.Locator("//button[normalize-space()='Create a New Context']");



        public async Task<string> GetBuilderPageTitle()
        {
            return await GetPageTitleText();
        }


        public async Task<ContextSettingsPage> ClickCreateNewContextBtn()
        {
            await CreateNewContextBtn.ClickAsync();
            return new ContextSettingsPage(Page);
        }
    }
}
