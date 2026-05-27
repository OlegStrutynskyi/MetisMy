using MetisPlaywright.Pages;
using System;
using System.Collections.Generic;
using System.Text;
using FluentAssertions;

namespace MetisPlaywright.Tests
{
    public class TemplatesTests : BaseTest
    {
        [Test]
        public async Task T01_Templates_DefaultView()
        {
            var expectedTitle = "Templates Overview";
            var templatesPage = new TemplatesPage(Fixture.Page);
            await templatesPage.GetTemplatesPageAutoTests1();
            var actualTitle = await templatesPage.GetTemplatesPageTitle();
            actualTitle.Should().Be(expectedTitle, "Templates page title is not correct.");
        }

        [Test]
        public async Task T02_Templates_ClickCreateNewTemplate()
        {
            var templatesPage = new TemplatesPage(Fixture.Page);
            await templatesPage.GetTemplatesPageAutoTests1();
            await templatesPage.ClickCreateNewTemplateBtn();
            var templateSettingsModal = templatesPage.GetTemplateSettingsModal();
            templateSettingsModal.Should().NotBeNull("Template Settings modal should be visible after clicking Create New Template button.");
        }

        [Test]
        public async Task T03_Templates_CreateTemplateModal_View()
        {
            var expectedTitle = "Create Template";
            var templatesPage = new TemplatesPage(Fixture.Page);
            await templatesPage.GetTemplatesPageAutoTests1();
            await templatesPage.ClickCreateNewTemplateBtn();
            var actualTitle = await templatesPage.GetTemplateSettingsTitle();
            var nameInput = templatesPage.GetTemplateSettingsNameInput();
            var descriptionInput = templatesPage.GetTemplateSettingsDescriptionInput();
            var cancelBtn = templatesPage.GetTemplateSettingsCancelBtn();
            var saveBtn = templatesPage.GetTemplateSettingsSaveBtn();
            var closeIcon = templatesPage.GetTemplateSettingsCloseIcon();
            actualTitle.Should().Be(expectedTitle, "Template Settings modal title is not correct.");
            nameInput.Should().NotBeNull("Name input should be visible in Template Settings modal.");
            descriptionInput.Should().NotBeNull("Description input should be visible in Template Settings modal.");
            cancelBtn.Should().NotBeNull("Cancel button should be visible in Template Settings modal.");
            saveBtn.Should().NotBeNull("Save button should be visible in Template Settings modal.");
            closeIcon.Should().NotBeNull("Close icon should be visible in Template Settings modal.");
        }

        [Test]
        public async Task T04_Templates_CreateTemplateModal_EmptyFields()
        {
            var expectedNameError = "'Name' is required";
            var templatesPage = new TemplatesPage(Fixture.Page);
            await templatesPage.GetTemplatesPageAutoTests1();
            await templatesPage.ClickCreateNewTemplateBtn();
            await templatesPage.ClickTemplateSettingsSaveBtn();
            var nameError = await templatesPage.GetTemplateSettingsNameError();
            nameError.Should().Contain(expectedNameError, "Name error message should be displayed when trying to save Template with empty Name.");
        }

        [Test]
        public async Task T05_Templates_CreateTemplate()
        {
            var expectedName = "AutoTests Template 1";
            var templatesPage = new TemplatesPage(Fixture.Page);
            await templatesPage.DeleteNewAutotestTemplateFromNeo4j(expectedName); // Ensure the test Template does not already exist in the database before running the test
            await templatesPage.GetTemplatesPageAutoTests1();
            var numberBefore = await templatesPage.GetGridTotalRecords();
            await templatesPage.ClickCreateNewTemplateBtn();
            await templatesPage.GetTemplateSettingsNameInput().FillAsync(expectedName);
            await templatesPage.ClickTemplateSettingsSaveBtn();
            var leftMenuPage = new LeftMenuPage(Fixture.Page);
            await leftMenuPage.ClickTemplatesIcon();
            var templatesPage2 = new TemplatesPage(Fixture.Page);
            var numberAfter = await templatesPage2.GetGridTotalRecords();
            var templateNames = await templatesPage2.GetTemplateNames();
            numberAfter.Should().Be(numberBefore + 1, "Total number of Templates should increase by 1 after creating a new Template.");
            templateNames.Should().Contain(expectedName, "Newly created Template should be present in the grid.");

            // Clean up - delete the test Template from the database after the test is completed
            await templatesPage2.DeleteNewAutotestTemplateFromNeo4j(expectedName);
        }
    }
}
