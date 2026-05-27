using Microsoft.Playwright;
using Neo4j.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.Playwright.Assertions;
using Config = MetisPlaywright.Utils.Config;

namespace MetisPlaywright.Pages
{
    public class AssetTypesPage : BasePage
    {
        public AssetTypesPage(IPage page) : base(page) { }

        private ILocator CreateAssetTypeBtn => Page.Locator("//button[normalize-space()='Create Asset Type']");

        //grid
        private ILocator GridAssetTypeName => Page.Locator("//tr/td[1]//span");
        private ILocator GridAssetTypeAssets => Page.Locator("//tr/td[2]//span");

        //Asset Type Settings modal
        private ILocator AssetTypeSettingsModal => Page.Locator("//div[@role='dialog']//h3[contains(text(),'Asset Type Settings')]").First;
        private ILocator AssetTypeSettingsTitle => Page.Locator("//div[@role='dialog']//h3").First;
        private ILocator AssetTypeSettingsNameInput => Page.Locator("//label[normalize-space()='Name']/following-sibling::div//input");
        private ILocator AssetTypeSettingsNameError => Page.Locator("//div[@role='dialog']//label[normalize-space()='Name']/following-sibling::div//div[contains(@class,'e-error')]");
        private ILocator AssetTypeSettingsCancelBtn => Page.Locator("//div[@role='dialog']//button[normalize-space()='Cancel']").First;
        private ILocator AssetTypeSettingsSaveBtn => Page.Locator("//div[@role='dialog']//button[normalize-space()='Save']").First;
        private ILocator AssetTypeSettingsCloseIcon => Page.Locator("//div[@role='dialog']//img[@src='/images/close.svg']").First;



        public async Task GetAssetTypesPageAutoTests1()
        {
            var resourceManagerPage = new ResourceManagerPage(Page);
            await resourceManagerPage.GetResourceManagerPageAutoTests1();
            await resourceManagerPage.ClickManageAssetTypesBtn();
            await Expect(GetPageTitleLocator()).ToHaveTextAsync("Asset Types");
        }
        public async Task GetAssetTypesPageAutoTestsEmpty()
        {
            var resourceManagerPage = new ResourceManagerPage(Page);
            await resourceManagerPage.GetResourceManagerPageAutoTestsEmpty();
            await resourceManagerPage.ClickManageAssetTypesBtn();
            await Expect(GetPageTitleLocator()).ToHaveTextAsync("Asset Types");
        }
        public async Task ClickCreateAssetTypeBtn()
        {
            await CreateAssetTypeBtn.ClickAsync();
            await Expect(AssetTypeSettingsModal).ToBeVisibleAsync();
        }

        //grid
        public async Task<List<string>> GetAssetTypeNames()
        {
            await GridAssetTypeName.First.WaitForAsync();
            var handles = await GridAssetTypeName.ElementHandlesAsync();
            var names = new List<string>(handles.Count);
            foreach (var handle in handles)
            {
                var text = (await handle.TextContentAsync()) ?? string.Empty;
                names.Add(text.Trim());
            }
            return names;
        }
        public async Task<int> GetAssetTypeNamesCount()
        {
            var handles = await GridAssetTypeName.AllTextContentsAsync();
            return handles.Count;
        }

        //Asset Type Settings modal
        public ILocator GetAssetTypeSettingsModal() => AssetTypeSettingsModal;
        public async Task<string> GetAssetTypeSettingsTitle()
        {
            await AssetTypeSettingsTitle.WaitForAsync();
            return (await AssetTypeSettingsTitle.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetAssetTypeSettingsNameInput() => AssetTypeSettingsNameInput;
        public async Task<string> GetAssetTypeSettingsNameError()
        {
            await AssetTypeSettingsNameError.WaitForAsync();
            return (await AssetTypeSettingsNameError.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetAssetTypeSettingsCancelBtn() => AssetTypeSettingsCancelBtn;
        public async Task ClickAssetTypeSettingsCancelBtn() => await AssetTypeSettingsCancelBtn.ClickAsync();
        public ILocator GetAssetTypeSettingsSaveBtn() => AssetTypeSettingsSaveBtn;
        public async Task ClickAssetTypeSettingsSaveBtn() => await AssetTypeSettingsSaveBtn.ClickAsync();
        public ILocator GetAssetTypeSettingsCloseIcon() => AssetTypeSettingsCloseIcon;
        public async Task ClickAssetTypeSettingsCloseIcon() => await AssetTypeSettingsCloseIcon.ClickAsync();


        //DB
        public async Task DeleteNewAutotestAssetTypeFromNeo4j(string name)
        {
            using var driver = GraphDatabase.Driver(Config.Neo4jConnectionStringTest, AuthTokens.Basic(Config.Neo4jUsernameTest, Config.Neo4jPasswordTest));
            await using var session = driver.AsyncSession();

            var cypher1 = $"MATCH (n:AssetType) WHERE n.Name = '{name}' DETACH DELETE n";

            await using var tx = await session.BeginTransactionAsync();
            var cursor1 = await tx.RunAsync(cypher1);
            await tx.CommitAsync();
        }

    }
}
