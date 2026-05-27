using MetisPlaywright.Utils;
using Microsoft.Playwright;
using Neo4j.Driver;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;
using Config = MetisPlaywright.Utils.Config;

namespace MetisPlaywright.Pages
{
    public class LabelsPage : BasePage
    {
        public LabelsPage(IPage page) : base(page) { }

        private ILocator CreateLabelBtn => Page.Locator("//button[normalize-space()='Create Label']");

        //grid
        private ILocator GridLabelName => Page.Locator("//tr/td[2]//span");


        //Create Label modal
        private ILocator CreateLabelModal => Page.Locator("//div[@role='dialog']//h3[contains(text(),'Label')]").First;
        private ILocator CreateLabelTitle => Page.Locator("//div[@role='dialog']//h3").First;
        private ILocator CreateLabelNameInput => Page.Locator("//label[normalize-space()='Name']/../following-sibling::div//input");
        private ILocator CreateLabelNameError => Page.Locator("//label[normalize-space()='Name']/../../following-sibling::div[contains(@class,'validation-message')]");
        private ILocator CreateLabelColorSelected => Page.Locator("//span[@class='e-split-preview']");
        private ILocator CreateLabelColorArrow => Page.Locator("//span[contains(@class, 'e-btn-icon e-icons')]");
        private ILocator CreateLabelColorOption => Page.Locator("//span[contains(@class, 'e-tile')]");
        private ILocator CreateLabelColorApplyBtn => Page.Locator("//button[normalize-space()='Apply']");
        private ILocator CreateLabelColorCancelBtn => Page.Locator("//button[@title='Cancel']");
        private ILocator CreateLabelCancelBtn => Page.Locator("//div[@role='dialog']//button[normalize-space()='Cancel']").First;
        private ILocator CreateLabelSaveBtn => Page.Locator("//div[@role='dialog']//button[normalize-space()='Create']").First;
        private ILocator CreateLabelCloseIcon => Page.Locator("//div[@role='dialog']//img[@src='/images/close.svg']").First;


        public async Task GetLabelsPageAutoTests1()
        {
            var leftMenu = new LeftMenuPage(Page);
            await leftMenu.GetLeftMenuPageAutoTests1();
            await leftMenu.ClickLabelsIcon();
            await GetPageTitleLocator().WaitForAsync();
            await Expect(GetPageTitleLocator()).ToHaveTextAsync("Labels");
        }
        public async Task<string> GetLabelsPageTitle()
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
        public async Task ClickCreateLabelBtn()
        {
            await CreateLabelBtn.ClickAsync();
            await Expect(CreateLabelModal).ToBeVisibleAsync();
        }

        //grid
        public async Task<List<string>> GetLabelNames()
        {
            await GridLabelName.First.WaitForAsync();
            var handles = await GridLabelName.ElementHandlesAsync();
            var names = new List<string>(handles.Count);
            foreach (var handle in handles)
            {
                var text = (await handle.TextContentAsync()) ?? string.Empty;
                if (!text.Contains("No label records"))
                {
                    names.Add(text.Trim());
                }
            }
            return names;
        }
        public async Task<int> GetLabelNamesCount()
        {
            var handles = await GridLabelName.AllTextContentsAsync();
            return handles.Count;
        }

        //Create Label modal
        public ILocator GetCreateLabelModal() => CreateLabelModal;
        public async Task<string> GetCreateLabelTitle()
        {
            await CreateLabelTitle.WaitForAsync();
            return (await CreateLabelTitle.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetCreateLabelNameInput() => CreateLabelNameInput;
        public async Task<string> GetCreateLabelNameError()
        {
            await CreateLabelNameError.WaitForAsync();
            return (await CreateLabelNameError.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetCreateLabelColorSelected() => CreateLabelColorSelected;
        public ILocator GetCreateLabelColorArrow() => CreateLabelColorArrow;
        public async Task ClickCreateLabelColorArrow() => await CreateLabelColorArrow.ClickAsync();
        public async Task ClickCreateLabelColorOptionRandomly()
        {
            var optionsCount = await CreateLabelColorOption.CountAsync();
            if (optionsCount == 0)
            {
                throw new InvalidOperationException("No color options available");
            }
            var random = new Random();
            var randomIndex = random.Next(0, optionsCount);
            await CreateLabelColorOption.Nth(randomIndex).ClickAsync();
        }
        public async Task ClickCreateLabelColorApplyBtn() => await CreateLabelColorApplyBtn.ClickAsync();
        public async Task ClickCreateLabelColorCancelBtn() => await CreateLabelColorCancelBtn.ClickAsync();
        public ILocator GetCreateLabelCancelBtn() => CreateLabelCancelBtn;
        public async Task ClickCreateLabelCancelBtn() => await CreateLabelCancelBtn.ClickAsync();
        public ILocator GetCreateLabelSaveBtn() => CreateLabelSaveBtn;
        public async Task ClickCreateLabelSaveBtn() => await CreateLabelSaveBtn.ClickAsync();
        public ILocator GetCreateLabelCloseIcon() => CreateLabelCloseIcon;
        public async Task ClickCreateLabelCloseIcon() => await CreateLabelCloseIcon.ClickAsync();

        //DB
        public async Task DeleteNewAutotestLabelFromNeo4j(string name)
        {
            using var driver = GraphDatabase.Driver(Config.Neo4jConnectionStringTest, AuthTokens.Basic(Config.Neo4jUsernameTest, Config.Neo4jPasswordTest));
            await using var session = driver.AsyncSession();

            var cypher1 = $"MATCH (n) WHERE n.DisplayName = '{name}' DETACH DELETE n";

            await using var tx = await session.BeginTransactionAsync();
            var cursor1 = await tx.RunAsync(cypher1);
            await tx.CommitAsync();
        }
    }
}
