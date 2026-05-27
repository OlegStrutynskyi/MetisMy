using FluentAssertions;
using MetisPlaywright.Pages;
using MetisPlaywright.Utils;
using Microsoft.Playwright.NUnit;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.Playwright.Assertions;

namespace MetisPlaywright.Tests
{
    public class PeopleTests : BaseTest
    {
        [Test]
        public async Task T01_People_DefaultView()
        {
            string expectedTitle = "People";

            var peoplePage = new PeoplePage(Fixture.Page);
            await peoplePage.GetPeoplePageAutoTests1();
            var actualTitle = await peoplePage.GetPageTitleText();
            actualTitle.Should().Be(expectedTitle, "People page title is not correct.");
        }

        [Test]
        public async Task T02_People_ClickCreatePersonBtn()
        {
            var peoplePage = new PeoplePage(Fixture.Page);
            await peoplePage.GetPeoplePageAutoTests1();
            await peoplePage.ClickCreatePersonBtn();
            var personModal = peoplePage.GetPersonSettingsModal();
            personModal.Should().NotBeNull("Person Settings modal should be displayed after clicking Create Person button.");
        }
        [Test]
        public async Task T03_People_PersonSettingsModal_View()
        {
            string expectedModalTitle = "Person Settings";
            var peoplePage = new PeoplePage(Fixture.Page);
            await peoplePage.GetPeoplePageAutoTests1();
            await peoplePage.ClickCreatePersonBtn();
            var actualModalTitle = await peoplePage.GetPersonSettingsTitle();
            var firstNameInput = peoplePage.GetPersonSettingsFirstNameInput();
            var lastNameInput = peoplePage.GetPersonSettingsLastNameInput();
            var emailInput = peoplePage.GetPersonSettingsEmailInput();
            var teamsInput = peoplePage.GetPersonSettingsTeamsInput();
            var cancelBtn = peoplePage.GetPersonSettingsCancelBtn();
            var saveBtn = peoplePage.GetPersonSettingsSaveBtn();
            var closeIcon = peoplePage.GetPersonSettingsCloseIcon();
            actualModalTitle.Should().Be(expectedModalTitle, "Person Settings modal title is not correct.");
            firstNameInput.Should().NotBeNull("First Name input should be displayed.");
            lastNameInput.Should().NotBeNull("Last Name input should be displayed.");
            emailInput.Should().NotBeNull("Email input should be displayed.");
            teamsInput.Should().NotBeNull("Teams input should be displayed.");
            cancelBtn.Should().NotBeNull("Cancel button should be displayed.");
            saveBtn.Should().NotBeNull("Save button should be displayed.");
            closeIcon.Should().NotBeNull("Close icon should be displayed.");
        }

        [Test]
        public async Task T04_People_PersonSettingsModal_EmptyFields()
        {
            var expectedFirstNameError = "'First Name' is required.";
            var expectedLastNameError = "'Last Name' is required.";
            var expectedEmailError = "'Email' is required.";

            var peoplePage = new PeoplePage(Fixture.Page);
            await peoplePage.GetPeoplePageAutoTests1();
            await peoplePage.ClickCreatePersonBtn();
            await peoplePage.ClickPersonSettingsSaveBtn();
            var firstNameError = await peoplePage.GetPersonSettingsFirstNameError();
            var lastNameError = await peoplePage.GetPersonSettingsLastNameError();
            var emailError = await peoplePage.GetPersonSettingsEmailError();
            firstNameError.Should().NotBeNull("First Name error message should be displayed when saving without entering a first name.");
            lastNameError.Should().NotBeNull("Last Name error message should be displayed when saving without entering a last name.");
            emailError.Should().NotBeNull("Email error message should be displayed when saving without entering an email.");
            firstNameError.Should().Be(expectedFirstNameError, "First Name error message is not correct.");
            lastNameError.Should().Be(expectedLastNameError, "Last Name error message is not correct.");
            emailError.Should().Be(expectedEmailError, "Email error message is not correct.");            
        }

        [Test]
        public async Task T05_People_PersonSettingsModal_TakenEmail()
        {
            var expectedEmailError = $"Email '{Config.CorrectEmailAutoTests1}' is already taken.";
            var autoTests1Email = Config.CorrectEmailAutoTests1;
            var autoTests1FirstName = "AutoTestsFirstName";
            var autoTests1LastName = "AutoTestsLastName";

            var peoplePage = new PeoplePage(Fixture.Page);
            await peoplePage.GetPeoplePageAutoTests1();
            await peoplePage.ClickCreatePersonBtn();
            await peoplePage.GetPersonSettingsFirstNameInput().FillAsync(autoTests1FirstName);
            await peoplePage.GetPersonSettingsLastNameInput().FillAsync(autoTests1LastName);
            await peoplePage.GetPersonSettingsEmailInput().FillAsync(autoTests1Email);
            await peoplePage.ClickPersonSettingsSaveBtn();
            var emailError = await peoplePage.GetPersonSettingsEmailError();
            emailError.Should().NotBeNull("Email error message should be displayed when using an already taken email.");
            emailError.Should().Be(expectedEmailError, "Email error message should indicate that the email is already taken.");
        }

        [Test]
        public async Task T06_People_PersonSettingsModal_IncorrectDataType()
        {
            var input = "1";
            var expectedFirstNameError = "'First Name' must be a valid name.";
            var expectedLastNameError = "'Last Name' must be a valid name.";
            var expectedEmailError = "Email must be a valid email address.";

            var peoplePage = new PeoplePage(Fixture.Page);
            await peoplePage.GetPeoplePageAutoTests1();
            await peoplePage.ClickCreatePersonBtn();
            await peoplePage.GetPersonSettingsFirstNameInput().FillAsync(input);
            await peoplePage.GetPersonSettingsLastNameInput().FillAsync(input);
            await peoplePage.GetPersonSettingsEmailInput().FillAsync(input);
            await peoplePage.ClickPersonSettingsSaveBtn();
            var firstNameError = await peoplePage.GetPersonSettingsFirstNameError();
            var lastNameError = await peoplePage.GetPersonSettingsLastNameError();
            var emailError = await peoplePage.GetPersonSettingsEmailError();

            firstNameError.Should().NotBeNull("First Name error message should be displayed when entering invalid data.");
            firstNameError.Should().Be(expectedFirstNameError, "First Name error message should indicate that the value must be valid.");

            lastNameError.Should().NotBeNull("Last Name error message should be displayed when entering invalid data.");
            lastNameError.Should().Be(expectedLastNameError, "Last Name error message should indicate that the value must be valid.");

            emailError.Should().NotBeNull("Email error message should be displayed when entering invalid data.");
            emailError.Should().Be(expectedEmailError, "Email error message should indicate that the value must be valid.");
        }

        [Test]
        public async Task T07_People_PersonSettingsModal_CreateNewUser_FullFlow()
        { 
            var firstName = "AutoTestsFirstName";
            var lastName = "AutoTestsLastName";
            var email = $"{Config.NewAutotestsUser}";
            var expectedStatus1 = "Invited";
            var expectedStatus2 = "Active";
            var expectedStatus3 = "Deactivated";
            var mailboxUrl = $"https://app.endtest.io/mailbox?email={email}";
            var expectedDashboardTitle = "Dashboard";
            var expectedErrorMessage = "This account is currently deactivated. Access is restricted. Please reach out to Metis Support for further guidance.";

            var peoplePage = new PeoplePage(Fixture.Page);
            // Clean up any existing test data for the new user before starting the test
            await peoplePage.DeleteNewAutotestPersonFromPostgresSQL(email);
            await peoplePage.DeleteNewAutotestPersonFromNeo4j(email);

            await peoplePage.GetPeoplePageAutoTests1();
            Thread.Sleep(1000);
            var initialPersonCount = await peoplePage.GetGridPersonsCount();
            await peoplePage.ClickCreatePersonBtn();
            await peoplePage.GetPersonSettingsFirstNameInput().FillAsync(firstName);
            await peoplePage.GetPersonSettingsLastNameInput().FillAsync(lastName);
            await peoplePage.GetPersonSettingsEmailInput().FillAsync(email);
            await peoplePage.ClickPersonSettingsSaveBtn();
            Thread.Sleep(1000); // Wait for the new person to be added to the grid
            var finalPersonCount = await peoplePage.GetGridPersonsCount();
            var actualStatus1 = await peoplePage.GetGridNewAutotestPersonStatus();
            
            finalPersonCount.Should().Be(initialPersonCount + 1, "A new person should be added to the grid after saving.");
            actualStatus1.Should().Be(expectedStatus1, "The status of the new person should be 'Invited'.");

            //set up a password for the new user to change their status to 'Active'
            var leftMenuPage = new LeftMenuPage(Fixture.Page);
            await leftMenuPage.ClickLogOutIcon();
            Thread.Sleep(5000); //wait for the email to arrive in the mailbox          
            var createCompanyPage = new CreateCompanyPage(Fixture.Page);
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
            await loginPage.GetEmailInput().FillAsync(email);
            await loginPage.GetPasswordInput().FillAsync(Config.CorrectPasswordAutoTests1);
            await loginPage.ClickLoginBtn();
            var dashboardPage = new DashboardPage(Fixture.Page);
            var actualDashboardTitle = await dashboardPage.GetDashboardTitle();
            actualDashboardTitle.Should().Contain(expectedDashboardTitle, "Logging in with correct credentials should navigate to the Dashboard page.");

            //log back in as admin and check that the new user's status has changed to 'Active'
            var leftMenuPage2 = new LeftMenuPage(Fixture.Page);
            await leftMenuPage2.ClickLogOutIcon();
            var peoplePage2 = new PeoplePage(Fixture.Page);
            await peoplePage2.GetPeoplePageAutoTests1();
            var actualStatus2 = await peoplePage2.GetGridNewAutotestPersonStatus();
            actualStatus2.Should().Be(expectedStatus2, "The status of the new person should be 'Active'.");

            //deactivate the new user and check that their status has changed to 'Deactivated'
            await peoplePage2.ClickGridNewAutotestPerson3dotsDeactivate();
            Thread.Sleep(1000); //wait for the status to update in the grid
            var actualStatus3 = await peoplePage2.GetGridNewAutotestPersonStatus();
            actualStatus3.Should().Be(expectedStatus3, "The status of the new person should be 'Deactivated'.");

            //try to log in as the deactivated user and verify that they cannot log in
            var leftMenuPage3 = new LeftMenuPage(Fixture.Page);
            await leftMenuPage3.ClickLogOutIcon();
            var loginPage2 = new LoginPage(Fixture.Page);
            await loginPage2.GetEmailInput().FillAsync(email);
            await loginPage2.GetPasswordInput().FillAsync(Config.CorrectPasswordAutoTests1);
            await loginPage2.ClickLoginBtn();
            var actualErrorMessage = await loginPage2.GetLoginPageGeneralErrorMessage();
            actualErrorMessage.Should().Be(expectedErrorMessage, "An incorrect account should show the general login failure message.");

            //log in back as admin and reactivate the user, then verify that they can log in again
            await loginPage2.GetEmailInput().ClearAsync();
            await loginPage2.GetPasswordInput().ClearAsync();
            var peoplePage3 = new PeoplePage(Fixture.Page);
            await peoplePage3.GetPeoplePageAutoTests1();
            await peoplePage3.ClickGridNewAutotestPerson3dotsActivate();
            Thread.Sleep(1000); //wait for the status to update in the grid
            var actualStatus4 = await peoplePage3.GetGridNewAutotestPersonStatus();
            actualStatus4.Should().Be(expectedStatus2, "The status of the new person should be 'Active'.");
            var leftMenuPage4 = new LeftMenuPage(Fixture.Page);
            await leftMenuPage4.ClickDashboardIcon();
            await leftMenuPage4.ClickLogOutIcon();
            var loginPage3 = new LoginPage(Fixture.Page);
            await loginPage3.GetEmailInput().FillAsync(email);
            await loginPage3.GetPasswordInput().FillAsync(Config.CorrectPasswordAutoTests1);
            await loginPage3.ClickLoginBtn();
            var dashboardPage2 = new DashboardPage(Fixture.Page);
            var actualDashboardTitle2 = await dashboardPage2.GetDashboardTitle();
            actualDashboardTitle2.Should().Contain(expectedDashboardTitle, "Logging in with correct credentials should navigate to the Dashboard page.");

            // Clean up - delete the newly created person from the database
            await peoplePage.DeleteNewAutotestPersonFromPostgresSQL(email);
            await peoplePage.DeleteNewAutotestPersonFromNeo4j(email);
        }
    }
}
