using FluentAssertions;
using MetisPlaywright.Pages;
using System;
using System.Collections.Generic;
using System.Text;
using MetisPlaywright.Utils;

namespace MetisPlaywright.Tests
{
    public class ContextExplorerTests : BaseTest
    {
        [Test]
        public async Task T01_ContextExplorer_DefaultView()
        {
            var expectedTitle = "Contexts";
            var contextExplorerPage = new ContextExplorerPage(Fixture.Page);
            await contextExplorerPage.GetContextExplorerPageAutoTestsEmpty();
            var actualTitle = await contextExplorerPage.GetContextExplorerPageTitle();
            var createContextBtn = contextExplorerPage.GetCreateNewContextBtn();
            var createCustomerAccountBtn = contextExplorerPage.GetCreateNewCustomerAccountBtn();
            var labelFilter = contextExplorerPage.GetLabelFilter();
            var accountFilter = contextExplorerPage.GetAccountFilter();
            var dateRangeFilter = contextExplorerPage.GetDateRangeFilter();
            var columnsBtn = contextExplorerPage.GetColumnsBtn();
            actualTitle.Should().Be(expectedTitle, "Context Explorer page title is not correct.");
            createContextBtn.Should().NotBeNull("Create New Context button should be visible.");
            createCustomerAccountBtn.Should().NotBeNull("Create New Customer Account button should be visible.");
            labelFilter.Should().NotBeNull("Label filter should be visible.");
            accountFilter.Should().NotBeNull("Account filter should be visible.");
            dateRangeFilter.Should().NotBeNull("Date range filter should be visible.");
            columnsBtn.Should().NotBeNull("Columns button should be visible.");
        }

        [Test]
        public async Task T02_ContextExplorer_ClickCreateContext()
        {
            var expectedTitle = "Builder";
            var contextExplorerPage = new ContextExplorerPage(Fixture.Page);
            await contextExplorerPage.GetContextExplorerPageAutoTests1();
            var builderPage = await contextExplorerPage.ClickCreateNewContextBtn();
            var actualTitle = await builderPage.GetPageTitleText();
            actualTitle.Should().Be(expectedTitle, "Builder page title is not correct after clicking Create New Context button.");
        }

        [Test]
        public async Task T03_ContextExplorer_ClickCreateCustomerAccount()
        {
            var expectedTitle = "Create New Customer Account";
            var contextExplorerPage = new ContextExplorerPage(Fixture.Page);
            await contextExplorerPage.GetContextExplorerPageAutoTests1();
            var customerAccountPage = await contextExplorerPage.ClickCreateNewCustomerAccountBtn();
            var actualTitle = await customerAccountPage.GetPageTitleText();
            actualTitle.Should().Be(expectedTitle, "Create Customer Account page title is not correct after clicking Create New Customer Account button.");
        }

        [Test]
        public async Task T04_ContextExplorer_LabelFilter()
        {
            var expectedLabel = $"{Config.DefaultCoreLabel}";
            var contextExplorerPage = new ContextExplorerPage(Fixture.Page);
            await contextExplorerPage.GetContextExplorerPageAutoTests1();
            var labelOptions = await contextExplorerPage.GetLabelFilterOptions();
            labelOptions.Should().Contain(expectedLabel, "Label filter dropdown should contain the core label.");
        }

        [Test]
        public async Task T05_ContextExplorer_CreateContext()
        {
            var expectedName = "AutoTests Context 1";
            var contextExplorerPage = new ContextExplorerPage(Fixture.Page);
            await contextExplorerPage.DeleteNewAutotestContextFromNeo4j(expectedName); // Ensure the test Context does not already exist in the database before running the test
            await contextExplorerPage.GetContextExplorerPageAutoTests1();
            var numberBefore = await contextExplorerPage.GetGridRecordsCount();
            var builderPage = await contextExplorerPage.ClickCreateNewContextBtn();
            var contextSettingsPage = await builderPage.ClickCreateNewContextBtn();
            await contextSettingsPage.GetContextTitleInput().FillAsync(expectedName);
            await contextSettingsPage.GetContextDescriptionInput().FillAsync("This is a Context created by an automated test.");
            await contextSettingsPage.SelectCustomerAccountOptionRandomly();
            await contextSettingsPage.ClickContextSettingsLabelsTab();
            await contextSettingsPage.SelectLabelsInputJob();
            await contextSettingsPage.ClickContextSettingsCreateBtn();
            var leftmenuPage = new LeftMenuPage(Fixture.Page);
            await leftmenuPage.ClickContextExplorerIcon();
            var contextExplorerPage2 = new ContextExplorerPage(Fixture.Page);
            var numberAfter = await contextExplorerPage2.GetGridRecordsCount();
            var contextNames = await contextExplorerPage2.GetContextNames();
            numberAfter.Should().Be(numberBefore + 1, "Total number of Contexts should increase by 1 after creating a new Context.");
            contextNames.Should().Contain(expectedName, "Newly created Context should be present in the grid.");
            // Clean up - delete the test Context from the database after the test is completed
            await contextExplorerPage2.DeleteNewAutotestContextFromNeo4j(expectedName);
        }
    }
}
