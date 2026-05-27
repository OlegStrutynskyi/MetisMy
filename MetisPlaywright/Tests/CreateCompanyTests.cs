using FluentAssertions;
using MetisPlaywright.API;
using MetisPlaywright.Pages;
using MetisPlaywright.Utils;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace MetisPlaywright.Tests
{
    public class CreateCompanyTests : BaseTest
    {
        [Test]
        public async Task T01_CreateCompany_ValidData()
        {
            var mailboxUrl = $"https://app.endtest.io/mailbox?email={Config.CorrectEmailNewCompany1}";
            var expectedDashboardTitle = $"{Config.DefaultCoreLabel}s Dashboard";

            var createCompanyPage = new CreateCompanyPage(Fixture.Page);
            //delete company and user from PostgreSQL database if they already exist to ensure a clean state for the test
            await createCompanyPage.DeleteNewCompanyFromPostgreSQL(Config.CorrectEmailNewCompany1);
            Thread.Sleep(2000); //wait for the changes to be applied in the database

            //create new company and user via API
            var requestContext = await createCompanyPage.CreateRequestContext();
            var response = await requestContext.PostAsync("setup", new APIRequestContextOptions
            {
                DataObject = new
                {
                    user = new
                    {
                        email = $"{Config.CorrectEmailNewCompany1}",
                        firstName = "AutoTestUserOne",
                        lastName = "PlaywrightOne",
                        status = 1
                    },
                    company = new
                    {
                        name = "AutoTestsNewCompany1",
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
            await loginPage.GetEmailInput().FillAsync(Config.CorrectEmailNewCompany1);
            await loginPage.GetPasswordInput().FillAsync(Config.CorrectPasswordAutoTests1);
            await loginPage.ClickLoginBtn();
            
            var dashboardPage = new DashboardPage(Fixture.Page);
            var actualDashboardTitle = await dashboardPage.GetDashboardTitle();
            actualDashboardTitle.Should().Be(expectedDashboardTitle, "Logging in with correct credentials should navigate to the Dashboard page.");

            //revert changes -> delete company and user from database
            await createCompanyPage.DeleteNewCompanyFromPostgreSQL(Config.CorrectEmailNewCompany1);
            await createCompanyPage.DeleteNewCompanyFromNeo4j(Config.CorrectEmailNewCompany1);
        }
    }
}
