using MetisPlaywright.Utils;
using Microsoft.Playwright;
using Neo4j.Driver;
using Npgsql;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;
using Config = MetisPlaywright.Utils.Config;

namespace MetisPlaywright.Pages
{
    public class PeoplePage : BasePage
    {
        public PeoplePage(IPage page) : base(page) { }

        private ILocator CreatePersonBtn => Page.Locator("//button[normalize-space()='Create Person']").First;

        //grid
        private ILocator GridEmptyMessage => Page.Locator("//tr/td//span[contains(., 'No')]");
        private ILocator GridPersonName => Page.Locator("//tr/td[1]//span[@class='ml-4']");
        private ILocator GridPersonEmail => Page.Locator("//tr/td[2]//span[@class='text-pmgrey-600']");
        private ILocator GridNewAutotestPersonStatus => Page.Locator("//span[normalize-space()='metis_autotests_new@endtest-mail.io']/ancestor::td/following-sibling::td[2]//span[@class='e-chip-text']");
        private ILocator GridNewAutotestPerson3dots => Page.Locator("//span[normalize-space()='metis_autotests_new@endtest-mail.io']/ancestor::td/following-sibling::td[3]//span[contains(@class, 'e-icons')]");
        private ILocator GridNewAutotestPerson3dotsDeactivate => Page.Locator("//div[@class='e-tip-content']//p[normalize-space()='Deactivate']");
        private ILocator GridNewAutotestPerson3dotsActivate => Page.Locator("//div[@class='e-tip-content']//p[normalize-space()='Activate']");
        private ILocator GridTotalRecords => Page.Locator("//span[contains(@class,'e-pagecountmsg')]");

        //Person Settings modal
        private ILocator PersonSettingsModal => Page.Locator("//div[@role='dialog']//h3[contains(text(),'Person Settings')]").First;
        private ILocator PersonSettingsTitle => Page.Locator("//div[@role='dialog']//h3").First;
        private ILocator PersonSettingsFirstNameInput => Page.Locator("//label[normalize-space()='First Name']/following-sibling::div//input");
        private ILocator PersonSettingsFirstNameError => Page.Locator("//div[@role='dialog']//label[normalize-space()='First Name']/following-sibling::div//div[contains(@class,'e-error')]");
        private ILocator PersonSettingsLastNameInput => Page.Locator("//label[normalize-space()='Last Name']/following-sibling::div//input");
        private ILocator PersonSettingsLastNameError => Page.Locator("//label[normalize-space()='Last Name']/following-sibling::div//div[contains(@class,'e-error')]");
        private ILocator PersonSettingsEmailInput => Page.Locator("//label[normalize-space()='Email']/following-sibling::div//input");
        private ILocator PersonSettingsEmailError => Page.Locator("//label[normalize-space()='Email']/following-sibling::div//div[contains(@class,'e-error')]");
        private ILocator PersonSettingsTeamsInput => Page.Locator("//label[normalize-space()='Teams']/following-sibling::div//input");
        private ILocator PersonSettingsCancelBtn => Page.Locator("//div[@role='dialog']//button[normalize-space()='Cancel']").First;
        private ILocator PersonSettingsSaveBtn => Page.Locator("//div[@role='dialog']//button[normalize-space()='Save']").First;
        private ILocator PersonSettingsCloseIcon => Page.Locator("//div[@role='dialog']//img[@src='/images/close.svg']").First;



        public async Task GetPeoplePageAutoTests1()
        {
            var leftMenu = new LeftMenuPage(Page);
            await leftMenu.GetLeftMenuPageAutoTests1();
            await leftMenu.ClickPeopleIcon();
            await GetPageTitleLocator().WaitForAsync();
            await Expect(GetPageTitleLocator()).ToHaveTextAsync("People");
        }
        
        public async Task ClickCreatePersonBtn()
        {
            await CreatePersonBtn.ClickAsync();            
        }


        //grid
        public async Task<List<string>> GetGridPersonNames()
        {
            await GridPersonName.First.WaitForAsync();

            var handles = await GridPersonName.ElementHandlesAsync();
            var names = new List<string>(handles.Count);
            foreach (var handle in handles)
            {
                var text = (await handle.TextContentAsync()) ?? string.Empty;
                names.Add(text.Trim());
            }
            return names;
        }
        public async Task<List<string>> GetGridPersonEmails()
        {
            await GridPersonEmail.First.WaitForAsync();

            var handles = await GridPersonEmail.ElementHandlesAsync();
            var emails = new List<string>(handles.Count);
            foreach (var handle in handles)
            {
                var text = (await handle.TextContentAsync()) ?? string.Empty;
                emails.Add(text.Trim());
            }
            return emails;
        }
        public async Task<int> GetGridPersonsCount()
        {
            var handles = await GridPersonName.AllTextContentsAsync();
            return handles.Count;
        }
        public async Task<string> GetGridNewAutotestPersonStatus()
        {
            return (await GridNewAutotestPersonStatus.TextContentAsync()) ?? string.Empty;
        }

        public async Task HoverOverGridNewAutotestPerson3dots()
        {
            await GridNewAutotestPerson3dots.HoverAsync();
        }
        public async Task ClickGridNewAutotestPerson3dotsDeactivate()
        {
            await HoverOverGridNewAutotestPerson3dots();
            await GridNewAutotestPerson3dotsDeactivate.ClickAsync();
        }
        public async Task ClickGridNewAutotestPerson3dotsActivate()
        {
            await HoverOverGridNewAutotestPerson3dots();
            await GridNewAutotestPerson3dotsActivate.ClickAsync();
        }

        


        //Person Settings modal
        public ILocator GetPersonSettingsModal () => PersonSettingsModal;
        public async Task<string> GetPersonSettingsTitle()
        {
            await PersonSettingsTitle.WaitForAsync();
            return (await PersonSettingsTitle.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetPersonSettingsFirstNameInput() => PersonSettingsFirstNameInput;
        public async Task<string> GetPersonSettingsFirstNameError()
        {
            await PersonSettingsFirstNameError.WaitForAsync();
            return (await PersonSettingsFirstNameError.TextContentAsync()) ?? string.Empty;
        }
        public ILocator FirstNameError() => PersonSettingsFirstNameError;
        public ILocator GetPersonSettingsLastNameInput() => PersonSettingsLastNameInput;
        public async Task<string> GetPersonSettingsLastNameError()
        {
            await PersonSettingsLastNameError.WaitForAsync();
            return (await PersonSettingsLastNameError.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetPersonSettingsEmailInput() => PersonSettingsEmailInput;
        public async Task<string> GetPersonSettingsEmailError()
        {
            await PersonSettingsEmailError.WaitForAsync();
            return (await PersonSettingsEmailError.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetPersonSettingsTeamsInput() => PersonSettingsTeamsInput;
        public ILocator GetPersonSettingsCancelBtn() => PersonSettingsCancelBtn;
        public async Task ClickPersonSettingsCancelBtn() => await PersonSettingsCancelBtn.ClickAsync();
        public ILocator GetPersonSettingsSaveBtn() => PersonSettingsSaveBtn;
        public async Task ClickPersonSettingsSaveBtn() => await PersonSettingsSaveBtn.ClickAsync();
        public ILocator GetPersonSettingsCloseIcon() => PersonSettingsCloseIcon;
        public async Task ClickPersonSettingsCloseIcon() => await PersonSettingsCloseIcon.ClickAsync();


        //DB
        public async Task DeleteNewAutotestPersonFromPostgresSQL(string email)
        {
            var query = $"DELETE FROM public.\"Users\" WHERE \"Email\"='{email}'";
            string connectionString = Config.PostgreSqlConnectionStringTest;
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand command = new NpgsqlCommand(query, connection);
                connection.Open();
                var reader = command.ExecuteReader();
                connection.Close();
            }
        }

        public async Task DeleteNewAutotestPersonFromNeo4j(string email)
        {
            using var driver = GraphDatabase.Driver(Config.Neo4jConnectionStringTest, AuthTokens.Basic(Config.Neo4jUsernameTest, Config.Neo4jPasswordTest));
            await using var session = driver.AsyncSession();

            var cypher1 = $"MATCH (n:Person) WHERE n.Name = '{email}' DETACH DELETE n";
            
            await using var tx = await session.BeginTransactionAsync();
            var cursor1 = await tx.RunAsync(cypher1);
            await tx.CommitAsync();            
        }
    
    }
}
