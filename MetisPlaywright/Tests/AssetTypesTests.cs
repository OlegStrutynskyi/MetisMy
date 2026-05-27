using FluentAssertions;
using MetisPlaywright.Pages;
using System;
using System.Collections.Generic;
using System.Text;

namespace MetisPlaywright.Tests
{
    public class AssetTypesTests  : BaseTest
    {
        [Test]
        public async Task T01_AssetTypes_DefaultView()
        {
            var expectedTitle = "Asset Types";
            var expectedMessage = "No asset type records";
            var assetTypesPage = new AssetTypesPage(Fixture.Page);
            await assetTypesPage.GetAssetTypesPageAutoTestsEmpty();
            var actualTitle = await assetTypesPage.GetPageTitleText();
            var actualMessage = await assetTypesPage.GetGridEmptyMessage();
            actualTitle.Should().Be(expectedTitle, "Asset Types page title is not correct.");
            actualMessage.Should().Be(expectedMessage, "Grid empty message is not correct when there are no Asset Types.");
        }

        [Test]
        public async Task T02_AssetTypes_ClickCreateAssetType()
        {
            var assetTypesPage = new AssetTypesPage(Fixture.Page);
            await assetTypesPage.GetAssetTypesPageAutoTests1();
            await assetTypesPage.ClickCreateAssetTypeBtn();
            var assetTypeModal = assetTypesPage.GetAssetTypeSettingsModal();
            assetTypeModal.Should().NotBeNull("Asset Type Settings modal should be visible after clicking Create Asset Type button.");
        }

        [Test]
        public async Task T03_AssetTypes_AssetTypeSettingsModal_View()
        {
            var expectedTitle = "Asset Type Settings";
            var assetTypesPage = new AssetTypesPage(Fixture.Page);
            await assetTypesPage.GetAssetTypesPageAutoTests1();
            await assetTypesPage.ClickCreateAssetTypeBtn();
            var actualTitle = await assetTypesPage.GetAssetTypeSettingsTitle();
            var nameInput = assetTypesPage.GetAssetTypeSettingsNameInput();
            var cancelBtn = assetTypesPage.GetAssetTypeSettingsCancelBtn();
            var saveBtn = assetTypesPage.GetAssetTypeSettingsSaveBtn();
            var closeIcon = assetTypesPage.GetAssetTypeSettingsCloseIcon();
            actualTitle.Should().Be(expectedTitle, "Asset Type Settings modal title is not correct.");
            nameInput.Should().NotBeNull("Name input should be visible in Asset Type Settings modal.");
            cancelBtn.Should().NotBeNull("Cancel button should be visible in Asset Type Settings modal.");
            saveBtn.Should().NotBeNull("Save button should be visible in Asset Type Settings modal.");
            closeIcon.Should().NotBeNull("Close icon should be visible in Asset Type Settings modal.");
        }

        [Test]
        public async Task T04_AssetTypes_AssetTypeSettingsModal_EmptyField()
        {
            var expectedNameError = "'Name' is required";
            var assetTypesPage = new AssetTypesPage(Fixture.Page);
            await assetTypesPage.GetAssetTypesPageAutoTests1();
            await assetTypesPage.ClickCreateAssetTypeBtn();
            await assetTypesPage.ClickAssetTypeSettingsSaveBtn();
            var nameError = await assetTypesPage.GetAssetTypeSettingsNameError();
            nameError.Should().Contain(expectedNameError, "Name error message should be displayed when trying to save Asset Type with empty Name.");
        }

        [Test]
        public async Task T05_AssetTypes_CreateAssetType()
        {
            var expectedName = "AutoTests Asset Type 1";
            var assetTypesPage = new AssetTypesPage(Fixture.Page);
            await assetTypesPage.DeleteNewAutotestAssetTypeFromNeo4j(expectedName); // Ensure the test Asset Type does not already exist in the database before running the test
            await assetTypesPage.GetAssetTypesPageAutoTests1();
            var numberBefore = await assetTypesPage.GetGridTotalRecords();
            await assetTypesPage.ClickCreateAssetTypeBtn();
            await assetTypesPage.GetAssetTypeSettingsNameInput().FillAsync(expectedName);
            await assetTypesPage.ClickAssetTypeSettingsSaveBtn();
            var numberAfter = await assetTypesPage.GetGridTotalRecords();
            var assetTypeNames = await assetTypesPage.GetAssetTypeNames();
            numberAfter.Should().Be(numberBefore + 1, "Total number of Asset Types should increase by 1 after creating a new Asset Type.");
            assetTypeNames.Should().Contain(expectedName, "Newly created Asset Type should be present in the grid.");

            // Clean up - delete the test Asset Type from the database after the test is completed
            await assetTypesPage.DeleteNewAutotestAssetTypeFromNeo4j(expectedName);
        }
    }
}
