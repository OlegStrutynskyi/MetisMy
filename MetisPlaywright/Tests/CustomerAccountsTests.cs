using FluentAssertions;
using MetisPlaywright.Pages;
using System;
using System.Collections.Generic;
using System.Text;

namespace MetisPlaywright.Tests
{
    public class CustomerAccountsTests : BaseTest
    {
        [Test]
        public async Task T01_CustomerAccounts_DefaultView()
        {
            var expectedTitle = "Customer Accounts";
            var expectedMessage = "No customer records";
            var customerAccountsPage = new CustomerAccountsPage(Fixture.Page);
            await customerAccountsPage.GetCustomerAccountsPageAutoTestsEmpty();
            var actualTitle = await customerAccountsPage.GetPageTitle();
            var actualMessage = await customerAccountsPage.GetGridEmptyMessage();
            actualTitle.Should().Be(expectedTitle, "Customer Accounts page title is not correct.");
            actualMessage.Should().Be(expectedMessage, "The empty grid message is not correct.");
        }
        
        [Test]
        public async Task T02_CustomerAccounts_NotEmptyGrid()
        {
            var customerAccountsPage = new CustomerAccountsPage(Fixture.Page);
            await customerAccountsPage.GetCustomerAccountsPageAutoTests1();
            var names = await customerAccountsPage.GetGridCustomerNames();
            names.Count.Should().BeGreaterThan(0, "The customer grid should contain at least one customer");
        }

        [Test]
        public async Task T03_CustomerAccounts_ClickCreateNewCustomer()
        {
            var expectedTitle = "Create New Customer Account";
            var customerAccountsPage = new CustomerAccountsPage(Fixture.Page);
            await customerAccountsPage.GetCustomerAccountsPageAutoTestsEmpty();
            var companyDetailsPage = await customerAccountsPage.ClickCreateCustomerAccountBtn();
            var actualTitle = await companyDetailsPage.GetPageTitle();
            actualTitle.Should().Be(expectedTitle, "Create New Customer Account page should open after clicking Create Customer Account");
        }

        [Test]
        public async Task T04_CustomerAccounts_CreateNewCustomer()
        {
            var expectedName = $"AutoTests Customer {DateTime.Now:yyyy-MM-dd HH:mm:ss}";

            var customerAccountsPage = new CustomerAccountsPage(Fixture.Page);
            await customerAccountsPage.GetCustomerAccountsPageAutoTests1();
            Thread.Sleep(2000); // Wait for the grid to load and display the correct customer count
            var numberBefore = await customerAccountsPage.GetGridTotalRecords();
            Console.WriteLine($"Number of customers before creating a new one: {numberBefore}");
            var companyDetailsPage = await customerAccountsPage.ClickCreateCustomerAccountBtn();
            await companyDetailsPage.GetCustomerNameInput().FillAsync(expectedName);
            await companyDetailsPage.SelectIndustryOptionRandomly();
            await companyDetailsPage.ClickSaveBtn();
            var customerAccountsPage2 = new CustomerAccountsPage(Fixture.Page);
            Thread.Sleep(2000); // Wait for the grid to load and display the correct customer count
            var numberAfter = await customerAccountsPage2.GetGridTotalRecords();
            Console.WriteLine($"Number of customers after creating a new one: {numberAfter}");
            numberAfter.Should().Be(numberBefore + 1, "The customer count should increase after creating a new customer");
            var namesBeforeDeletion = await customerAccountsPage2.GetGridCustomerNames();
            namesBeforeDeletion.Should().Contain(expectedName, "The new customer should be in the grid");

            //reverting the changes in the database to keep the tests idempotent
            await customerAccountsPage2.DeleteAutoTestCustomerFromDB();
            Thread.Sleep(2000);//wait for the deletion to be processed in the database
            await Fixture.Page.ReloadAsync();
            Thread.Sleep(2000); // Wait for the grid to load and display the correct customer count
            var numberAfterDeletion = await customerAccountsPage2.GetGridTotalRecords();
            Console.WriteLine($"Number of customers after deleting the test customer: {numberAfterDeletion}");
            numberAfterDeletion.Should().Be(numberBefore, "The customer count should be the same as before after deleting the test customer");
            var namesAfterDeletion = await customerAccountsPage2.GetGridCustomerNames();
            namesAfterDeletion.Should().NotContain(expectedName, "The deleted customer should not be in the grid");
        }
    }
}
