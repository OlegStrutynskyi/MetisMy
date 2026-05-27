using Config = MetisPlaywright.Utils.Config;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using Neo4j.Driver;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using System.Collections.Generic;
using static System.Net.WebRequestMethods;

namespace MetisPlaywright.Pages
{
    public class CustomerAccountsPage : BasePage
    {
        public CustomerAccountsPage(IPage page) : base(page) { }

        private ILocator PageTitle => Page.Locator("//h1").First;
        private ILocator CreateCustomerAccountBtn => Page.Locator("//button[normalize-space()='Create Customer Account']").First;

        //grid
        private ILocator GridEmptyMessage => Page.Locator("//tr/td//span[contains(., 'No')]");
        private ILocator GridCustomerName => Page.Locator("//tr/td[1]//span[@class='ml-4 truncate text-base']");
        private ILocator GridTotalRecords => Page.Locator("//span[contains(@class,'e-pagecountmsg')]");



        public async Task GetCustomerAccountsPageAutoTestsEmpty()
        {
            var leftMenu = new LeftMenuPage(Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickCustomerAccountsIcon();
            await PageTitle.WaitForAsync();
            await Expect(PageTitle).ToHaveTextAsync("Customer Accounts");
        }
        public async Task GetCustomerAccountsPageAutoTests1()
        {
            var leftMenu = new LeftMenuPage(Page);
            await leftMenu.GetLeftMenuPageAutoTests1();
            await leftMenu.ClickCustomerAccountsIcon();
            await PageTitle.WaitForAsync();
            await Expect(PageTitle).ToHaveTextAsync("Customer Accounts");
        }
        public async Task<string> GetPageTitle()
        {
            await PageTitle.WaitForAsync();
            return (await PageTitle.TextContentAsync()) ?? string.Empty;
        }
        public async Task<CompanyDetailsPage> ClickCreateCustomerAccountBtn()
        {
            await CreateCustomerAccountBtn.ClickAsync();
            await PageTitle.WaitForAsync();
            await Expect(PageTitle).ToHaveTextAsync("Create New Customer Account");
            return new CompanyDetailsPage(Page);
        }


        //grid
        public async Task<string> GetGridEmptyMessage()
        {
            await GridEmptyMessage.WaitForAsync();
            await Expect(GridEmptyMessage).ToContainTextAsync("No");
            return (await GridEmptyMessage.TextContentAsync()) ?? string.Empty;
        }
        public async Task<List<string>> GetGridCustomerNames()
        {
            await GridCustomerName.First.WaitForAsync();

            var handles = await GridCustomerName.ElementHandlesAsync();
            var names = new List<string>(handles.Count);
            foreach (var handle in handles)
            {
                var text = (await handle.TextContentAsync()) ?? string.Empty;
                names.Add(text.Trim());
            }
            return names;
        }
        public async Task<int> GetGridCustomerCount()
        {
            var handles = await GridCustomerName.AllTextContentsAsync();
            return handles.Count;
        }
        public async Task<int> GetGridTotalRecords()
        {
            string full = await GridTotalRecords.TextContentAsync();
            string a = full.Split("(")[1];
            int count = int.Parse(a.Split(" ")[0]);
            return count;
        }


        //Neo4j 

        public async Task DeleteAutoTestCustomerFromDB()
        {
            using var driver = GraphDatabase.Driver(Config.Neo4jConnectionStringTest, AuthTokens.Basic(Config.Neo4jUsernameTest, Config.Neo4jPasswordTest));
            await using var session = driver.AsyncSession();

            var cypher1 = @"MATCH (n:CustomerAccountEntity) WHERE n.Name STARTS WITH 'AutoTests' DETACH DELETE n";
            var cypher2 = @"MATCH (n:CustomerAccount) WHERE n.Name STARTS WITH 'AutoTests' DETACH DELETE n";

            // start a transaction, run the query, then read results
            await using var tx = await session.BeginTransactionAsync();
            var cursor1 = await tx.RunAsync(cypher1);
            var cursor2 = await tx.RunAsync(cypher2);
            await tx.CommitAsync();
        }



        public async Task<string> GetLastCustomer()
        {
            using var driver = GraphDatabase.Driver("neo4j+s://4f1d2c8b.databases.neo4j.io", AuthTokens.Basic("neo4j", "0hfQ_UxUfOvesJ4Z7RNxFGjSFA2pdd1Nov1iVC6zAwY"));
            await using var session = driver.AsyncSession();

            var cypher = @"MATCH (n:CustomerAccountEntity) RETURN n ORDER BY n.DateCreated DESC LIMIT 1";

            // start a transaction, run the query, then read results
            await using var tx = await session.BeginTransactionAsync();
            var cursor = await tx.RunAsync(cypher);
            var records = await cursor.ToListAsync();

            if (records.Count == 0)
            {
                await tx.CommitAsync();
                return string.Empty;
            }

            var record = records[0];
            var node = record["n"].As<INode>();

            // Try common property keys for the customer's name
            string name = string.Empty;
            if (node.Properties != null)
            {
                if (node.Properties.TryGetValue("name", out var val) || node.Properties.TryGetValue("Name", out val))
                {
                    name = val?.ToString() ?? string.Empty;
                }
            }

            Console.WriteLine($"Last customer name: {name}");

            await tx.CommitAsync();
            return name;
        }


    }
}


