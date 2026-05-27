using MetisPlaywright.Utils;
using Microsoft.Playwright;
using Neo4j.Driver;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;
using Config = MetisPlaywright.Utils.Config;

namespace MetisPlaywright.Pages
{
    public class TemplatesPage : BasePage
    {
        public TemplatesPage(IPage page) : base(page) { }

        private ILocator CreateNewTemplateBtn => Page.Locator("//button[normalize-space()='Create New Template']");

        //grid
        private ILocator GridTemplateName => Page.Locator("//tr/td[1]//span");


        //Template Settings modal
        private ILocator TemplateSettingsModal => Page.Locator("//div[@role='dialog']//h3[contains(text(),'Template')]").First;
        private ILocator TemplateSettingsTitle => Page.Locator("//div[@role='dialog']//h3").First;
        private ILocator TemplateSettingsNameInput => Page.Locator("//label[normalize-space()='Template Name']/following-sibling::div//input");
        private ILocator TemplateSettingsNameError => Page.Locator("//div[@role='dialog']//label[normalize-space()='Template Name']/following-sibling::div//div[contains(@class,'text-red-600')]");
        private ILocator TemplateSettingsDescriptionInput => Page.Locator("//label[normalize-space()='Template Description']/following-sibling::div//textarea");
        private ILocator TemplateSettingsCancelBtn => Page.Locator("//div[@role='dialog']//button[normalize-space()='Cancel']").First;
        private ILocator TemplateSettingsSaveBtn => Page.Locator("//div[@role='dialog']//button[normalize-space()='Save Template']").First;
        private ILocator TemplateSettingsCloseIcon => Page.Locator("//div[@role='dialog']//img[@src='/images/close.svg']").First;


        public async Task GetTemplatesPageAutoTests1()
        {
            var leftMenu = new LeftMenuPage(Page);
            await leftMenu.GetLeftMenuPageAutoTests1();
            await leftMenu.ClickTemplatesIcon();
            await GetPageTitleLocator().WaitForAsync();
            await Expect(GetPageTitleLocator()).ToHaveTextAsync("Templates Overview");
        }
        public async Task<string> GetTemplatesPageTitle()
        {
            var full = await GetPageTitleText();
            if (full.Contains("\n"))
            {
                var a = full.Split("\n")[1].Trim();
                return a;
            }
            else
            {
                return full;
            }            
        }
        public async Task ClickCreateNewTemplateBtn()
        {
            await CreateNewTemplateBtn.ClickAsync();
            await Expect(TemplateSettingsModal).ToBeVisibleAsync();
        }

        //grid
        public async Task<List<string>> GetTemplateNames()
        {
            await GridTemplateName.First.WaitForAsync();
            var handles = await GridTemplateName.ElementHandlesAsync();
            var names = new List<string>(handles.Count);
            foreach (var handle in handles)
            {
                var text = (await handle.TextContentAsync()) ?? string.Empty;
                if (!text.Contains("No templates records"))
                {
                    names.Add(text.Trim());
                }
            }
            return names;
        }
        public async Task<int> GetTemplateNamesCount()
        {
            var handles = await GridTemplateName.AllTextContentsAsync();
            return handles.Count;
        }

        //Template Settings modal
        public ILocator GetTemplateSettingsModal() => TemplateSettingsModal;
        public async Task<string> GetTemplateSettingsTitle()
        {
            await TemplateSettingsTitle.WaitForAsync();
            return (await TemplateSettingsTitle.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetTemplateSettingsNameInput() => TemplateSettingsNameInput;
        public async Task<string> GetTemplateSettingsNameError()
        {
            await TemplateSettingsNameError.WaitForAsync();
            return (await TemplateSettingsNameError.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetTemplateSettingsDescriptionInput() => TemplateSettingsDescriptionInput;
        public ILocator GetTemplateSettingsCancelBtn() => TemplateSettingsCancelBtn;
        public async Task ClickTemplateSettingsCancelBtn() => await TemplateSettingsCancelBtn.ClickAsync();
        public ILocator GetTemplateSettingsSaveBtn() => TemplateSettingsSaveBtn;
        public async Task ClickTemplateSettingsSaveBtn() => await TemplateSettingsSaveBtn.ClickAsync();
        public ILocator GetTemplateSettingsCloseIcon() => TemplateSettingsCloseIcon;
        public async Task ClickTemplateSettingsCloseIcon() => await TemplateSettingsCloseIcon.ClickAsync();


        //DB
        public async Task DeleteNewAutotestTemplateFromNeo4j(string name)
        {
            using var driver = GraphDatabase.Driver(Config.Neo4jConnectionStringTest, AuthTokens.Basic(Config.Neo4jUsernameTest, Config.Neo4jPasswordTest));
            await using var session = driver.AsyncSession();

            var cypher1 = $"MATCH (n:Template) WHERE n.Name = '{name}' DETACH DELETE n";

            await using var tx = await session.BeginTransactionAsync();
            var cursor1 = await tx.RunAsync(cypher1);
            await tx.CommitAsync();
        }
    }
}
