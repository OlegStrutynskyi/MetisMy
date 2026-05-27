using FluentAssertions;
using MetisPlaywright.Pages;
using System;
using System.Collections.Generic;
using System.Text;

namespace MetisPlaywright.Tests
{
    public class ResourceManagerTests : BaseTest
    {
        [Test]
        public async Task T01_ResourceManager_DefaultView()
        {
            var expectedTitle = "Resource Manager";
            var expectedMessage = "No resource records";
            var resourceManagerPage = new ResourceManagerPage(Fixture.Page);
            await resourceManagerPage.GetResourceManagerPageAutoTestsEmpty();
            var actualTitle = await resourceManagerPage.GetPageTitleText();
            var actualMessage = await resourceManagerPage.GetGridEmptyMessage();
            actualTitle.Should().Be(expectedTitle, "Resource Manager page title is not correct.");
            actualMessage.Should().Be(expectedMessage, "Grid empty message is not correct when there are no resources.");
        }

        [Test]
        public async Task T02_ResourceManager_ClickCreateResourceBtn()
        {
            var resourceManagerPage = new ResourceManagerPage(Fixture.Page);
            await resourceManagerPage.GetResourceManagerPageAutoTests1();
            await resourceManagerPage.ClickCreateResourceBtn();
            var resourceModal = resourceManagerPage.GetResourceSettingsModal();
            resourceModal.Should().NotBeNull("Resource Settings modal should be visible after clicking Create Resource button.");
        }

        [Test]
        public async Task T03_ResourceManager_ResourceSettings_View()
        {
            var expectedModalTitle = "Resource Settings";
            var resourceManagerPage = new ResourceManagerPage(Fixture.Page);
            await resourceManagerPage.GetResourceManagerPageAutoTests1();
            await resourceManagerPage.ClickCreateResourceBtn();
            var actualModalTitle = await resourceManagerPage.GetResourceSettingsTitle();
            var nameField = resourceManagerPage.GetResourceSettingsNameInput();
            var typeDropdown = resourceManagerPage.GetResourceSettingsTypeDropdown();
            var saveBtn = resourceManagerPage.GetResourceSettingsSaveBtn();
            var cancelBtn = resourceManagerPage.GetResourceSettingsCancelBtn();
            var closeIcon = resourceManagerPage.GetResourceSettingsCloseIcon();
            actualModalTitle.Should().Be(expectedModalTitle, "Resource Settings modal title is not correct.");
            nameField.Should().NotBeNull("Name input field should be visible.");
            typeDropdown.Should().NotBeNull("Type dropdown should be visible.");
            saveBtn.Should().NotBeNull("Save button should be visible.");
            cancelBtn.Should().NotBeNull("Cancel button should be visible.");
            closeIcon.Should().NotBeNull("Close icon should be visible.");
        }

        [Test]
        public async Task T04_ResourceManager_ResourceSettings_TypeDropdownOptions()
        {
            var expectedOptions = new List<string> { "Asset", "Consumable", "Credential", "Knowledge", "Skill" };
            var resourceManagerPage = new ResourceManagerPage(Fixture.Page);
            await resourceManagerPage.GetResourceManagerPageAutoTests1();
            await resourceManagerPage.ClickCreateResourceBtn();
            var options = await resourceManagerPage.GetResourceSettingsTypeDropdownOptions();
            options.Should().BeEquivalentTo(expectedOptions, "Type dropdown options are not correct.");
        }

        [Test]
        public async Task T05_ResourceManager_ResourceSettings_EmptyFields()
        {
            var expectedNameError = "'Name' is required";
            var expectedTypeError = "'Type' is required";
            var resourceManagerPage = new ResourceManagerPage(Fixture.Page);
            await resourceManagerPage.GetResourceManagerPageAutoTests1();
            await resourceManagerPage.ClickCreateResourceBtn();
            await resourceManagerPage.ClickResourceSettingsSaveBtn();
            var nameError = await resourceManagerPage.GetResourceSettingsNameError();
            var typeError = await resourceManagerPage.GetResourceSettingsTypeError();
            nameError.Should().Contain(expectedNameError, "Name error message should indicate that the field is required.");
            typeError.Should().Contain(expectedTypeError, "Type error message should indicate that the field is required.");
        }

        [Test]
        public async Task T06_ResourceManager_CreateNewSkill()
        {
            var expectedName = "Autotests Skill 1";
            var expectedType = "Skill";
            var resourceManagerPage = new ResourceManagerPage(Fixture.Page);
            await resourceManagerPage.DeleteNewAutotestResourceFromNeo4j(expectedName); // Ensure the skill doesn't already exist before the test
            await resourceManagerPage.GetResourceManagerPageAutoTests1();
            var numberBefore = await resourceManagerPage.GetGridTotalRecords();
            await resourceManagerPage.ClickCreateResourceBtn();
            await resourceManagerPage.GetResourceSettingsNameInput().FillAsync(expectedName);
            await resourceManagerPage.ClickResourceSettingsTypeDropdownOption(expectedType);
            await resourceManagerPage.ClickResourceSettingsSaveBtn();
            var numberAfter = await resourceManagerPage.GetGridTotalRecords();
            var names = await resourceManagerPage.GetGridResourceNames();
            numberAfter.Should().Be(numberBefore + 1, "Total records should increase by 1 after creating a new resource.");
            names.Should().Contain(expectedName, "Created resource should be visible in the grid with the correct name.");

            //reverse changes - delete created resource
            await resourceManagerPage.DeleteNewAutotestResourceFromNeo4j(expectedName);
        }

        [Test]
        public async Task T07_ResourceManager_CreateNewCredential()
        {
            var expectedName = "Autotests Credential 1";
            var expectedType = "Credential";
            var resourceManagerPage = new ResourceManagerPage(Fixture.Page);
            await resourceManagerPage.DeleteNewAutotestResourceFromNeo4j(expectedName); // Ensure the credential doesn't already exist before the test
            await resourceManagerPage.GetResourceManagerPageAutoTests1();
            var numberBefore = await resourceManagerPage.GetGridTotalRecords();
            await resourceManagerPage.ClickCreateResourceBtn();
            await resourceManagerPage.GetResourceSettingsNameInput().FillAsync(expectedName);
            await resourceManagerPage.ClickResourceSettingsTypeDropdownOption(expectedType);
            await resourceManagerPage.ClickResourceSettingsSaveBtn();
            var numberAfter = await resourceManagerPage.GetGridTotalRecords();
            var names = await resourceManagerPage.GetGridResourceNames();
            numberAfter.Should().Be(numberBefore + 1, "Total records should increase by 1 after creating a new resource.");
            names.Should().Contain(expectedName, "Created resource should be visible in the grid with the correct name.");
            //reverse changes - delete created resource
            await resourceManagerPage.DeleteNewAutotestResourceFromNeo4j(expectedName);
        }

        [Test]
        public async Task T08_ResourceManager_CreateNewKnowledge()
        {
            var expectedName = "Autotests Knowledge 1";
            var expectedType = "Knowledge";
            var resourceManagerPage = new ResourceManagerPage(Fixture.Page);
            await resourceManagerPage.DeleteNewAutotestResourceFromNeo4j(expectedName); // Ensure the knowledge resource doesn't already exist before the test
            await resourceManagerPage.GetResourceManagerPageAutoTests1();
            var numberBefore = await resourceManagerPage.GetGridTotalRecords();
            await resourceManagerPage.ClickCreateResourceBtn();
            await resourceManagerPage.GetResourceSettingsNameInput().FillAsync(expectedName);
            await resourceManagerPage.ClickResourceSettingsTypeDropdownOption(expectedType);
            await resourceManagerPage.ClickResourceSettingsSaveBtn();
            var numberAfter = await resourceManagerPage.GetGridTotalRecords();
            var names = await resourceManagerPage.GetGridResourceNames();
            numberAfter.Should().Be(numberBefore + 1, "Total records should increase by 1 after creating a new resource.");
            names.Should().Contain(expectedName, "Created resource should be visible in the grid with the correct name.");
            //reverse changes - delete created resource
            await resourceManagerPage.DeleteNewAutotestResourceFromNeo4j(expectedName);
        }

        [Test]
        public async Task T09_ResourceManager_CreateNewConsumable()
        {
            var expectedName = "Autotests Consumable 1";
            var expectedVolume = "111";
            var expectedType = "Consumable";
            var expectedUnit = "Foot";
            var resourceManagerPage = new ResourceManagerPage(Fixture.Page);
            await resourceManagerPage.DeleteNewAutotestResourceFromNeo4j(expectedName); // Ensure the consumable resource doesn't already exist before the test
            await resourceManagerPage.GetResourceManagerPageAutoTests1();
            var numberBefore = await resourceManagerPage.GetGridTotalRecords();
            await resourceManagerPage.ClickCreateResourceBtn();
            await resourceManagerPage.GetResourceSettingsNameInput().FillAsync(expectedName);
            await resourceManagerPage.ClickResourceSettingsTypeDropdownOption(expectedType);
            await resourceManagerPage.GetResourceSettingsVolumeInStockInput().PressSequentiallyAsync(expectedVolume, new() { Delay = 100 });
            await resourceManagerPage.ClickResourceSettingsUnitOfMeasureDropdownOption(expectedUnit);
            await resourceManagerPage.ClickResourceSettingsSaveBtn();
            var numberAfter = await resourceManagerPage.GetGridTotalRecords();
            var names = await resourceManagerPage.GetGridResourceNames();
            numberAfter.Should().Be(numberBefore + 1, "Total records should increase by 1 after creating a new resource.");
            names.Should().Contain(expectedName, "Created resource should be visible in the grid with the correct name.");
            //reverse changes - delete created resource
            await resourceManagerPage.DeleteNewAutotestResourceFromNeo4j(expectedName);
        }

        [Test]
        public async Task T10_ResourceManager_CreateNewAsset()
        {
            var expectedName = "Autotests Asset 1";
            var expectedType = "Asset";
            var expectedAssetType = "DONT DELETE Asset Type 1";
            var resourceManagerPage = new ResourceManagerPage(Fixture.Page);
            await resourceManagerPage.DeleteNewAutotestResourceFromNeo4j(expectedName); // Ensure the asset resource doesn't already exist before the test
            await resourceManagerPage.GetResourceManagerPageAutoTests1();
            var numberBefore = await resourceManagerPage.GetGridTotalRecords();
            await resourceManagerPage.ClickCreateResourceBtn();
            await resourceManagerPage.GetResourceSettingsNameInput().FillAsync(expectedName);
            await resourceManagerPage.ClickResourceSettingsTypeDropdownOption(expectedType);
            await resourceManagerPage.ClickResourceSettingsAssetTypeDropdownOption(expectedAssetType);
            await resourceManagerPage.ClickResourceSettingsSaveBtn();
            var numberAfter = await resourceManagerPage.GetGridTotalRecords();
            var names = await resourceManagerPage.GetGridResourceNames();
            numberAfter.Should().Be(numberBefore + 1, "Total records should increase by 1 after creating a new resource.");
            names.Should().Contain(expectedName, "Created resource should be visible in the grid with the correct name.");
            //reverse changes - delete created resource
            await resourceManagerPage.DeleteNewAutotestResourceFromNeo4j(expectedName);
        }
    }
}
