using System.Threading.Tasks;
using NUnit.Framework;
using MetisPlaywright.Pages;
using MetisPlaywright.Utils;
using FluentAssertions;
using System.Diagnostics.CodeAnalysis;
using static Microsoft.Playwright.Assertions;

namespace MetisPlaywright.Tests
{
    public class LeftMenuTests : BaseTest
    {
        [Test]
        public async Task T01_LeftMenu_NavigationItemsVisible()
        {
            var leftMenu = new LeftMenuPage(Fixture.Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            var dashboardIcon = leftMenu.GetDashboardIcon();
            //var reportsIcon = leftMenu.GetReportsIcon(); //it is hidden
            var contextExplorerIcon = leftMenu.GetContextExplorerIcon();
            var labelsIcon = leftMenu.GetLabelsIcon();
            var templatesIcon = leftMenu.GetTemplatesIcon();
            var resourceManagerIcon = leftMenu.GetResourceManagerIcon();
            var optimizationsIcon = leftMenu.GetOptimizationsIcon();
            var peopleIcon = leftMenu.GetPeopleIcon();
            var customerAccountsIcon = leftMenu.GetCustomerAccountsIcon();
            //var startOptimizationIcon = leftMenu.GetStartOptimizationIcon(); //it is hidden
            //var supportIcon = leftMenu.GetSupportIcon(); //it is hidden
            var settingsIcon = leftMenu.GetSettingsIcon();
            var logOutIcon = leftMenu.GetLogOutIcon();                       
            
            await ExpectVisibleAsync(dashboardIcon, "Dashboard icon should be visible in left menu.");
            //await ExpectVisibleAsync(reportsIcon, "Reports icon should be visible in left menu."); //it is hidden
            await ExpectVisibleAsync(contextExplorerIcon, "Context Explorer icon should be visible in left menu.");
            await ExpectVisibleAsync(labelsIcon, "Labels icon should be visible in left menu.");
            await ExpectVisibleAsync(templatesIcon, "Templates icon should be visible in left menu.");
            await ExpectVisibleAsync(resourceManagerIcon, "Resource Manager icon should be visible in left menu.");
            await ExpectVisibleAsync(optimizationsIcon, "Optimizations icon should be visible in left menu."); //it is hidden
            await ExpectVisibleAsync(peopleIcon, "People icon should be visible in left menu.");
            await ExpectVisibleAsync(customerAccountsIcon, "Customer Accounts icon should be visible in left menu.");
            //await ExpectVisibleAsync(startOptimizationIcon, "Start Optimization icon should be visible in left menu."); //it is hidden
            //await ExpectVisibleAsync(supportIcon, "Support icon should be visible in left menu."); //it is hidden
            await ExpectVisibleAsync(settingsIcon, "Settings icon should be visible in left menu.");
            await ExpectVisibleAsync(logOutIcon, "Log out icon should be visible in left menu.");
        }

        [Test]
        public async Task T02_LeftMenu_NavigateToContextExplorer()
        {
            string expectedUrl = "contexts";

            var leftMenu = new LeftMenuPage(Fixture.Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickContextExplorerIcon();
            var actualUrl = Fixture.Page.Url;
            actualUrl.Should().Contain(expectedUrl, "Clicking on Context Explorer icon should navigate to the Context Explorer page.");
        }

        [Test]
        public async Task T03_LeftMenu_NavigateToLabels()
        {
            string expectedUrl = "labels";

            var leftMenu = new LeftMenuPage(Fixture.Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickLabelsIcon();
            var actualUrl = Fixture.Page.Url;
            actualUrl.Should().Contain(expectedUrl, "Clicking on Labels icon should navigate to the Labels page.");
        }

        [Test]
        public async Task T04_LeftMenu_NavigateToTemplates()
        {
            string expectedUrl = "templates";

            var leftMenu = new LeftMenuPage(Fixture.Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickTemplatesIcon();
            var actualUrl = Fixture.Page.Url;
            actualUrl.Should().Contain(expectedUrl, "Clicking on Templates icon should navigate to the Templates page.");
        }

        [Test]
        public async Task T05_LeftMenu_NavigateToResourceManager()
        {
            string expectedUrl = "resources";

            var leftMenu = new LeftMenuPage(Fixture.Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickResourceManagerIcon();
            var actualUrl = Fixture.Page.Url;
            actualUrl.Should().Contain(expectedUrl, "Clicking on Resource Manager icon should navigate to the Resource Manager page.");
        }

        [Test]
        public async Task T06_LeftMenu_NavigateToPeople()
        {
            string expectedUrl = "people";

            var leftMenu = new LeftMenuPage(Fixture.Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickPeopleIcon();
            var actualUrl = Fixture.Page.Url;
            actualUrl.Should().Contain(expectedUrl, "Clicking on People icon should navigate to the People page.");
        }

        [Test]
        public async Task T07_LeftMenu_NavigateToCustomerAccounts()
        {
            string expectedUrl = "customers";

            var leftMenu = new LeftMenuPage(Fixture.Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickCustomerAccountsIcon();
            var actualUrl = Fixture.Page.Url;
            actualUrl.Should().Contain(expectedUrl, "Clicking on Customer Accounts icon should navigate to the Customer Accounts page.");
        }

        [Test]
        public async Task T08_LeftMenu_NavigateToSettings()
        {
            string expectedUrl = "settings";

            var leftMenu = new LeftMenuPage(Fixture.Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickSettingsIcon();
            var actualUrl = Fixture.Page.Url;
            actualUrl.Should().Contain(expectedUrl, "Clicking on Settings icon should navigate to the Settings page.");
        }

        [Test]
        public async Task T09_LeftMenu_ClickDashboardFromContextExplorer()
        {
            var expectedUrl = Config.BaseUrl + "?tab=all";

            var leftMenu = new LeftMenuPage(Fixture.Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickContextExplorerIcon();
            await leftMenu.ClickDashboardIcon();
            var actualUrl = Fixture.Page.Url;
            actualUrl.Should().Be(expectedUrl, "Clicking Dashboard from Context Explorer should navigate to the Dashboard with '?tab=all'.");
        }

        [Test]
        public async Task T10_LeftMenu_ClickUserIcon()
        {
            string expectedUrl1 = "people/";
            string expectedUrl2 = "?tab=contexts&contextsTab=all";

            var leftMenu = new LeftMenuPage(Fixture.Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickUserIcon();
            var actualUrl = Fixture.Page.Url;
            actualUrl.Should().Contain(expectedUrl1, "Clicking the user icon should navigate to a people URL.");
            actualUrl.Should().Contain(expectedUrl2, "Clicking the user icon should open contexts tab with all contexts selected.");
        }

        [Test]
        public async Task T11_LeftMenu_ClickLogOut()
        {
            string expectedUrl = "login";
            string expectedTitle = "Login";

            var leftMenu = new LeftMenuPage(Fixture.Page);
            await leftMenu.GetLeftMenuPageAutoTestsEmpty();
            await leftMenu.ClickLogOutIcon();
            var actualUrl = Fixture.Page.Url;
            actualUrl.Should().Contain(expectedUrl, "Clicking on Log out icon should navigate to the Login page.");

            var loginPage = new LoginPage(Fixture.Page);
            var actualTitle = await loginPage.GetLoginPageTitle();
            actualTitle.Should().Be(expectedTitle, "Login page title should be displayed after logging out.");
        }

        
    }   
}
