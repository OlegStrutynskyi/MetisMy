using MetisPlaywright.Utils;
using Microsoft.Playwright;
using Neo4j.Driver;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;
using Config = MetisPlaywright.Utils.Config;

namespace MetisPlaywright.Pages
{
    public class ResourceManagerPage : BasePage
    {
        public ResourceManagerPage(IPage page) : base(page) { }

        private ILocator ManageAssetTypesBtn => Page.Locator("//button[normalize-space()='Manage Asset Types']");
        private ILocator CreateResourceBtn => Page.Locator("//button[normalize-space()='Create Resource']");

        //grid
        private ILocator GridResourceName => Page.Locator("//tr/td[1]//span[@class='truncate text-base']");
        private ILocator GridResourceContexts => Page.Locator("//tr/td[2]//span");
        private ILocator GridResourceType => Page.Locator("//tr/td[3]//span[@class='e-chip-text']");
        private ILocator GridResourceStatus => Page.Locator("//tr/td[4]//span[@class='e-chip-text']");
        private ILocator GridNewAutotestSkillResourceName => Page.Locator("//span[normalize-space()='Autotests Skill 1']");
        private ILocator GridNewAutotestSkillResourceContexts => Page.Locator("//span[normalize-space()='Autotests Skill 1']/ancestor::td/following-sibling::td[1]//span");
        private ILocator GridNewAutotestSkillResourceType => Page.Locator("//span[normalize-space()='Autotests Skill 1']/ancestor::td/following-sibling::td[2]//span[@class='e-chip-text']");
        private ILocator GridNewAutotestSkillResourceStatus => Page.Locator("//span[normalize-space()='Autotests Skill 1']/ancestor::td/following-sibling::td[3]//span[@class='e-chip-text']");
        private ILocator GridNewAutotestSkillResource3dots => Page.Locator("//span[normalize-space()='Autotests Skill 1']/ancestor::td/following-sibling::td[4]//span[contains(@class, 'e-icons')]");
        private ILocator GridNewAutotestSkillResource3dotsDeactivate => Page.Locator("//div[@class='e-tip-content']//p[normalize-space()='Deactivate']");
        private ILocator GridNewAutotestSkillResource3dotsActivate => Page.Locator("//div[@class='e-tip-content']//p[normalize-space()='Activate']");
        

        //Resource Settings modal
        private ILocator ResourceSettingsModal => Page.Locator("//div[@role='dialog']//h3[contains(text(),'Resource Settings')]").First;
        private ILocator ResourceSettingsTitle => Page.Locator("//div[@role='dialog']//h3").First;
        private ILocator ResourceSettingsNameInput => Page.Locator("//label[normalize-space()='Name']/following-sibling::div//input");
        private ILocator ResourceSettingsNameError => Page.Locator("//div[@role='dialog']//label[normalize-space()='Name']/following-sibling::div//div[contains(@class,'e-error')]");
        private ILocator ResourceSettingsTypeDropdown => Page.Locator("//label[normalize-space()='Type']/following-sibling::div//input");
        private ILocator ResourceSettingsTypeDropdownArrow => Page.Locator("//label[normalize-space()='Type']/following-sibling::div");
        private ILocator ResourceSettingsTypeDropdownOption => Page.Locator("//li[contains(@class, 'e-list-item')]");
        private ILocator ResourceSettingsTypeDropdownAsset => Page.Locator("//li[normalize-space()='Asset']");
        private ILocator ResourceSettingsTypeDropdownConsumable => Page.Locator("//li[normalize-space()='Consumable']");
        private ILocator ResourceSettingsTypeDropdownCredential => Page.Locator("//li[normalize-space()='Credential']");
        private ILocator ResourceSettingsTypeDropdownKnowledge => Page.Locator("//li[normalize-space()='Knowledge']");
        private ILocator ResourceSettingsTypeDropdownSkill => Page.Locator("//li[normalize-space()='Skill']");
        private ILocator ResourceSettingsTypeError => Page.Locator("//div[@role='dialog']//label[normalize-space()='Type']/following-sibling::div//div[contains(@class,'e-error')]");   
        private ILocator ResourceSettingsVolumeInStockInput => Page.Locator("//label[normalize-space()='Volume in stock']/following-sibling::div//input");
        private ILocator ResourceSettingsUnitOfMeasureArrow => Page.Locator("//label[normalize-space()='Unit of measure']/following-sibling::div//span[contains(@class,'e-icons')]");
        private ILocator ResourceSettingsUnitOfMeasureDropdownAcre => Page.Locator("//li[normalize-space()='Acre']");
        private ILocator ResourceSettingsUnitOfMeasureDropdownCentimetre => Page.Locator("//li[normalize-space()='Centimetre']");
        private ILocator ResourceSettingsUnitOfMeasureDropdownCubicCentimetre => Page.Locator("//li[normalize-space()='Cubic centimetre']");
        private ILocator ResourceSettingsUnitOfMeasureDropdownCubicMetre => Page.Locator("//li[normalize-space()='Cubic metre']");
        private ILocator ResourceSettingsUnitOfMeasureDropdownFoot => Page.Locator("//li[normalize-space()='Foot']");
        private ILocator ResourceSettingsAssetTypeArrow => Page.Locator("//label[normalize-space()='Asset Type']/following-sibling::div//span[contains(@class,'e-icons')]");
        private ILocator ResourceSettingsAssetTypeDropdownAssetType1 => Page.Locator("//li[normalize-space()='Asset Type 1']");
        private ILocator ResourceSettingsAssetTypeDropdownAssetType2 => Page.Locator("//li[normalize-space()='Asset Type 2']");
        private ILocator ResourceSettingsCancelBtn => Page.Locator("//div[@role='dialog']//button[normalize-space()='Cancel']").First;
        private ILocator ResourceSettingsSaveBtn => Page.Locator("//div[@role='dialog']//button[normalize-space()='Save']").First;
        private ILocator ResourceSettingsCloseIcon => Page.Locator("//div[@role='dialog']//img[@src='/images/close.svg']").First;

        

        public async Task GetResourceManagerPageAutoTests1()
        {
            var leftMenu = new LeftMenuPage(Page);
            await leftMenu.GetLeftMenuPageAutoTests1();
            await leftMenu.ClickResourceManagerIcon();
            await GetPageTitleLocator().WaitForAsync();
            await Expect(GetPageTitleLocator()).ToHaveTextAsync("Resource Manager");
        }
        public async Task GetResourceManagerPageAutoTestsEmpty()
        {
            var leftMenu = new LeftMenuPage(Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickResourceManagerIcon();
            await GetPageTitleLocator().WaitForAsync();
            await Expect(GetPageTitleLocator()).ToHaveTextAsync("Resource Manager");
        }
        public async Task ClickManageAssetTypesBtn() => await ManageAssetTypesBtn.ClickAsync();
        public async Task ClickCreateResourceBtn()
        {
            await CreateResourceBtn.ClickAsync();
            await Expect(ResourceSettingsModal).ToBeVisibleAsync();
        }

        //grid
        public async Task<List<string>> GetGridResourceNames()
        {
            await GridResourceName.First.WaitForAsync();

            var handles = await GridResourceName.ElementHandlesAsync();
            var names = new List<string>(handles.Count);
            foreach (var handle in handles)
            {
                var text = (await handle.TextContentAsync()) ?? string.Empty;
                names.Add(text.Trim());
            }
            return names;
        }
        public async Task<int> GetGridResourcesCount()
        {
            var handles = await GridResourceName.AllTextContentsAsync();
            return handles.Count;
        }
        public async Task<string> GetGridNewAutotestSkillResourceName()
        {
            return (await GridNewAutotestSkillResourceName.TextContentAsync()) ?? string.Empty;
        }
        public async Task<string> GetGridNewAutotestSkillResourceContexts()
        {
            return (await GridNewAutotestSkillResourceContexts.TextContentAsync()) ?? string.Empty;
        }
        public async Task<string> GetGridNewAutotestSkillResourceType()
        {
            return (await GridNewAutotestSkillResourceType.TextContentAsync()) ?? string.Empty;
        }
        public async Task<string> GetGridNewAutotestSkillResourceStatus()
        {
            return (await GridNewAutotestSkillResourceStatus.TextContentAsync()) ?? string.Empty;
        }
        public async Task HoverOverGridNewAutotestSkillResource3dots()
        {
            await GridNewAutotestSkillResource3dots.HoverAsync();
        }
        public async Task ClickGridNewAutotestSkillResource3dotsDeactivate()
        {
            await HoverOverGridNewAutotestSkillResource3dots();
            await GridNewAutotestSkillResource3dotsDeactivate.ClickAsync();
        }
        public async Task ClickGridNewAutotestSkillResource3dotsActivate()
        {
            await HoverOverGridNewAutotestSkillResource3dots();
            await GridNewAutotestSkillResource3dotsActivate.ClickAsync();
        }

        //Resource Settings modal
        public ILocator GetResourceSettingsModal() => ResourceSettingsModal;
        public async Task<string> GetResourceSettingsTitle()
        {
            await ResourceSettingsTitle.WaitForAsync();
            return (await ResourceSettingsTitle.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetResourceSettingsNameInput() => ResourceSettingsNameInput;
        public async Task<string> GetResourceSettingsNameError()
        {
            await ResourceSettingsNameError.WaitForAsync();
            return (await ResourceSettingsNameError.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetResourceSettingsTypeDropdown() => ResourceSettingsTypeDropdown;
        public async Task<string> GetResourceSettingsTypeError()
        {
            await ResourceSettingsTypeError.WaitForAsync();
            return (await ResourceSettingsTypeError.TextContentAsync()) ?? string.Empty;
        }
        public async Task ClickResourceSettingsTypeDropdownArrow() => await ResourceSettingsTypeDropdownArrow.ClickAsync();
        public async Task<List<string>> GetResourceSettingsTypeDropdownOptions()
        {
            await ClickResourceSettingsTypeDropdownArrow();
            await ResourceSettingsTypeDropdownOption.First.WaitForAsync();
            var handles = await ResourceSettingsTypeDropdownOption.ElementHandlesAsync();
            var options = new List<string>(handles.Count);
            foreach (var handle in handles)
            {
                var text = (await handle.TextContentAsync()) ?? string.Empty;
                options.Add(text.Trim());
            }
            return options;
        }
        public async Task ClickResourceSettingsTypeDropdownOption(string option)
        {
            await ClickResourceSettingsTypeDropdownArrow();
            switch (option)
            {
                case "Asset":
                    await ResourceSettingsTypeDropdownAsset.ClickAsync();
                    break;
                case "Consumable":
                    await ResourceSettingsTypeDropdownConsumable.ClickAsync();
                    break;
                case "Credential":
                    await ResourceSettingsTypeDropdownCredential.ClickAsync();
                    break;
                case "Knowledge":
                    await ResourceSettingsTypeDropdownKnowledge.ClickAsync();
                    break;
                case "Skill":
                    await ResourceSettingsTypeDropdownSkill.ClickAsync();
                    break;
            }
        }
        public ILocator GetResourceSettingsVolumeInStockInput() => ResourceSettingsVolumeInStockInput;
        public async Task ClickResourceSettingsUnitOfMeasureArrow() => await ResourceSettingsUnitOfMeasureArrow.ClickAsync();
        public async Task ClickResourceSettingsUnitOfMeasureDropdownOption(string option)
        { 
            await ClickResourceSettingsUnitOfMeasureArrow();
            switch (option)
            {
                case "Acre":
                    await ResourceSettingsUnitOfMeasureDropdownAcre.ClickAsync();
                    break;
                case "Centimetre":
                    await ResourceSettingsUnitOfMeasureDropdownCentimetre.ClickAsync();
                    break;
                case "Cubic centimetre":
                    await ResourceSettingsUnitOfMeasureDropdownCubicCentimetre.ClickAsync();
                    break;
                case "Cubic metre":
                    await ResourceSettingsUnitOfMeasureDropdownCubicMetre.ClickAsync();
                    break;
                case "Foot":
                    await ResourceSettingsUnitOfMeasureDropdownFoot.ClickAsync();
                    break;
            }
        }
        public async Task ClickResourceSettingsAssetTypeArrow() => await ResourceSettingsAssetTypeArrow.ClickAsync();
        public async Task ClickResourceSettingsAssetTypeDropdownOption(string option)
        {
            await ClickResourceSettingsAssetTypeArrow();
            switch (option)
            {
                case "Asset Type 1":
                    await ResourceSettingsAssetTypeDropdownAssetType1.ClickAsync();
                    break;
                case "Asset Type 2":
                    await ResourceSettingsAssetTypeDropdownAssetType2.ClickAsync();
                    break;                
            }
        }
        public ILocator GetResourceSettingsCancelBtn() => ResourceSettingsCancelBtn;
        public async Task ClickResourceSettingsCancelBtn() => await ResourceSettingsCancelBtn.ClickAsync();
        public ILocator GetResourceSettingsSaveBtn() => ResourceSettingsSaveBtn;
        public async Task ClickResourceSettingsSaveBtn() => await ResourceSettingsSaveBtn.ClickAsync();
        public ILocator GetResourceSettingsCloseIcon() => ResourceSettingsCloseIcon;
        public async Task ClickResourceSettingsCloseIcon() => await ResourceSettingsCloseIcon.ClickAsync();


        //DB
        public async Task DeleteNewAutotestResourceFromNeo4j(string name)
        {
            using var driver = GraphDatabase.Driver(Config.Neo4jConnectionStringTest, AuthTokens.Basic(Config.Neo4jUsernameTest, Config.Neo4jPasswordTest));
            await using var session = driver.AsyncSession();

            var cypher1 = $"MATCH (n:Resource) WHERE n.Name = '{name}' DETACH DELETE n";

            await using var tx = await session.BeginTransactionAsync();
            var cursor1 = await tx.RunAsync(cypher1);
            await tx.CommitAsync();
        }

    }
}
