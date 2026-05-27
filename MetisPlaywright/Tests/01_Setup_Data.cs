using FluentAssertions;
using MetisPlaywright.Pages;
using MetisPlaywright.Utils;
using Microsoft.Playwright;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace MetisPlaywright.Tests
{
    public class _01_Setup_Data : BaseTest
    {
        // This class is intended for setting up any necessary data before running the tests for the very first time.
        // Each test method should be executed only once to create the required data, such as users, companies, etc., that will be used in subsequent tests.
        // Uncomment needed test to execute it, and make sure to comment it back after the data is created to avoid duplicate entries in the database.


        [Test]
        public async Task T01_Setup_AutoTestsUserAndCompany()
        {
            /*var mailboxUrl = $"https://app.endtest.io/mailbox?email={Config.CorrectEmailAutoTests1}";
            var expectedDashboardTitle = $"{Config.DefaultCoreLabel}s Dashboard";

            var createCompanyPage = new CreateCompanyPage(Fixture.Page);
            //create new company and user via API
            var requestContext = await createCompanyPage.CreateRequestContext();
            var response = await requestContext.PostAsync("setup", new APIRequestContextOptions
            {
                DataObject = new
                {
                    user = new
                    {
                        email = $"{Config.CorrectEmailAutoTests1}",
                        firstName = $"{Config.AutoTests1FirstName}",
                        lastName = $"{Config.AutoTests1LastName}",
                        status = 1
                    },
                    company = new
                    {
                        name = $"{Config.AutoTests1Company}",
                        coreLabel = $"{Config.DefaultCoreLabel}"
                    }
                }
            });

            //verify Response status code
            var statusCode = response.Status;
            statusCode.Should().Be(202, "Creating a new company with valid data should return status code 202 Accepted.");

            //navigate to mailbox and click on the link to set password for the new user
            Thread.Sleep(5000); //wait for the email to arrive in the mailbox          
            await Fixture.Page.GotoAsync(mailboxUrl);
            await createCompanyPage.ClickFinishLink();
            var setupLink = await createCompanyPage.GetFinishSetupLink();
            await Fixture.Page.GotoAsync(setupLink);

            //set a password for the new user
            var createPasswordPage = new CreatePasswordPage(Fixture.Page);
            await createPasswordPage.GetPasswordInput().FillAsync(Config.CorrectPasswordAutoTests1);
            await createPasswordPage.GetConfirmPasswordInput().FillAsync(Config.CorrectPasswordAutoTests1);
            await createPasswordPage.ClickSetPasswordButton();

            //assert that the user can log in successfully with the new credentials
            var loginPage = new LoginPage(Fixture.Page);
            await loginPage.GetEmailInput().FillAsync(Config.CorrectEmailAutoTests1);
            await loginPage.GetPasswordInput().FillAsync(Config.CorrectPasswordAutoTests1);
            await loginPage.ClickLoginBtn();

            var dashboardPage = new DashboardPage(Fixture.Page);
            var actualDashboardTitle = await dashboardPage.GetDashboardTitle();
            actualDashboardTitle.Should().Be(expectedDashboardTitle, "Logging in with correct credentials should navigate to the Dashboard page.");

            //delete company and user from database
            //await createCompanyPage.DeleteNewCompanyFromPostgreSQL(Config.CorrectEmailAutoTests1);
            //await createCompanyPage.DeleteNewCompanyFromNeo4j(Config.CorrectEmailAutoTests1);
            */
        }

        [Test]
        public async Task T02_Setup_ActivateOptimization()
        {
            /*
            
            //Get company UUID from database
            var companyUUID = await GetCompanyUUIDFromPostgreSQL(Config.CorrectEmailAutoTests1);

            //Activate optimization for the company via database update
            await ActivateOptimizationForAutoTestsCompany(companyUUID);

            */
        }

        [Test]
        public async Task T03_Setup_Empty_AutoTestsUserAndCompany()
        {
            /*
            var mailboxUrl = $"https://app.endtest.io/mailbox?email={Config.CorrectEmailEmptyAutoTests1}";
            var expectedDashboardTitle = $"{Config.DefaultCoreLabel}s Dashboard";

            var createCompanyPage = new CreateCompanyPage(Fixture.Page);
            //create new company and user via API
            var requestContext = await createCompanyPage.CreateRequestContext();
            var response = await requestContext.PostAsync("setup", new APIRequestContextOptions
            {
                DataObject = new
                {
                    user = new
                    {
                        email = $"{Config.CorrectEmailEmptyAutoTests1}",
                        firstName = $"{Config.AutoTestsEmptyFirstName}",
                        lastName = $"{Config.AutoTestsEmptyLastName}",
                        status = 1
                    },
                    company = new
                    {
                        name = $"{Config.AutoTestsEmptyCompany}",
                        coreLabel = $"{Config.DefaultCoreLabel}"
                    }
                }
            });

            //verify Response status code
            var statusCode = response.Status;
            statusCode.Should().Be(202, "Creating a new company with valid data should return status code 202 Accepted.");

            //navigate to mailbox and click on the link to set password for the new user
            Thread.Sleep(5000); //wait for the email to arrive in the mailbox          
            await Fixture.Page.GotoAsync(mailboxUrl);
            await createCompanyPage.ClickFinishLink();
            var setupLink = await createCompanyPage.GetFinishSetupLink();
            await Fixture.Page.GotoAsync(setupLink);

            //set a password for the new user
            var createPasswordPage = new CreatePasswordPage(Fixture.Page);
            await createPasswordPage.GetPasswordInput().FillAsync(Config.CorrectPasswordAutoTests1);
            await createPasswordPage.GetConfirmPasswordInput().FillAsync(Config.CorrectPasswordAutoTests1);
            await createPasswordPage.ClickSetPasswordButton();

            //assert that the user can log in successfully with the new credentials
            var loginPage = new LoginPage(Fixture.Page);
            await loginPage.GetEmailInput().FillAsync(Config.CorrectEmailEmptyAutoTests1);
            await loginPage.GetPasswordInput().FillAsync(Config.CorrectPasswordAutoTests1);
            await loginPage.ClickLoginBtn();

            var dashboardPage = new DashboardPage(Fixture.Page);
            var actualDashboardTitle = await dashboardPage.GetDashboardTitle();
            actualDashboardTitle.Should().Be(expectedDashboardTitle, "Logging in with correct credentials should navigate to the Dashboard page.");

            //delete company and user from database
            //await createCompanyPage.DeleteNewCompanyFromPostgreSQL(Config.CorrectEmailEmptyAutoTests1);
            //await createCompanyPage.DeleteNewCompanyFromNeo4j(Config.CorrectEmailEmptyAutoTests1);
            */
        }

        [Test]
        public async Task T04_Setup_Empty_ActivateOptimization()
        {
            /*
            //Get company UUID from database
            var companyUUID = await GetCompanyUUIDFromPostgreSQL(Config.CorrectEmailEmptyAutoTests1);

            //Activate optimization for the company via database update
            await ActivateOptimizationForAutoTestsCompany(companyUUID);
            */            
        }

        [Test]
        public async Task T05_Setup_CreateAssetType_AutoTests1()
        {
            /*
            var expectedName = "DONT DELETE Asset Type 1";
            var assetTypesPage = new AssetTypesPage(Fixture.Page);
            await assetTypesPage.GetAssetTypesPageAutoTests1();
            await assetTypesPage.ClickCreateAssetTypeBtn();
            await assetTypesPage.GetAssetTypeSettingsNameInput().FillAsync(expectedName);
            await assetTypesPage.ClickAssetTypeSettingsSaveBtn();
            Thread.Sleep(2000); //wait for the new Asset Type to be saved and appear in the grid
            var assetTypeNames = await assetTypesPage.GetAssetTypeNames();
            assetTypeNames.Should().Contain(expectedName, "Newly created Asset Type should be present in the grid.");
            */
        }

        [Test]
        public async Task T06_Setup_CreateCustomer_AutoTests1()
        {
            /*
            var expectedName = $"{Config.AutoTestsCustomer1}";
            var customerAccountsPage = new CustomerAccountsPage(Fixture.Page);
            await customerAccountsPage.GetCustomerAccountsPageAutoTests1();
            Thread.Sleep(2000); // Wait for the grid to load and display the correct customer count
            var companyDetailsPage = await customerAccountsPage.ClickCreateCustomerAccountBtn();
            await companyDetailsPage.GetCustomerNameInput().FillAsync(expectedName);
            await companyDetailsPage.SelectIndustryOptionRandomly();
            await companyDetailsPage.ClickSaveBtn();
            var customerAccountsPage2 = new CustomerAccountsPage(Fixture.Page);
            Thread.Sleep(2000); // Wait for the grid to load and display the correct customer count
            var customerNames = await customerAccountsPage2.GetGridCustomerNames();
            customerNames.Should().Contain(expectedName, "The new customer should be in the grid");
            */        
        }

        [Test]
        public async Task T07_Setup_CreateContext_AutoTests1()
        {
            /*
            var expectedName = $"{Config.AutoTestsContext1}";
            var contextExplorerPage = new ContextExplorerPage(Fixture.Page);
            await contextExplorerPage.GetContextExplorerPageAutoTests1();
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
            contextNames.Should().Contain(expectedName, "Newly created Context should be present in the grid.");
            */
        }





        public async Task<string> GetCompanyUUIDFromPostgreSQL(string email)
        {
            var query = $"SELECT \"CompanyId\" FROM public.\"Companies\" WHERE \"SystemAdminEmail\"='{email}'";
            string connectionString = Config.PostgreSqlConnectionStringTest;
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand command = new NpgsqlCommand(query, connection);
                connection.Open();
                var reader = command.ExecuteReader();
                string companyUUID = string.Empty;
                if (reader.Read())
                {
                    companyUUID = reader["CompanyId"].ToString() ?? string.Empty;
                }
                connection.Close();
                return companyUUID;
            }
        }
        public async Task ActivateOptimizationForAutoTestsCompany(string companyUUID)
        {
            var query = $"INSERT INTO public.\"CompanyFeatureFlags\" VALUES ('{companyUUID}', '{companyUUID}', 'optimization_feature', 't', '2026-05-01 00:00:00.000 + 0200', null);";
            string connectionString = Config.PostgreSqlConnectionStringTest;
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand command = new NpgsqlCommand(query, connection);
                connection.Open();
                var reader = command.ExecuteReader();
                connection.Close();
            }
        }
    }
}
