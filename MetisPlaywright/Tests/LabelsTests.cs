using FluentAssertions;
using MetisPlaywright.Pages;
using System;
using System.Collections.Generic;
using System.Text;

namespace MetisPlaywright.Tests
{
    public class LabelsTests : BaseTest
    {
        [Test]
        public async Task T01_Labels_DefaultView()
        {
            var expectedTitle = "Labels";
            var labelsPage = new LabelsPage(Fixture.Page);
            await labelsPage.GetLabelsPageAutoTests1();
            var actualTitle = await labelsPage.GetLabelsPageTitle();
            actualTitle.Should().Be(expectedTitle, "Labels page title is not correct.");
        }

        [Test]
        public async Task T02_Labels_ClickCreateLabel()
        {
            var labelsPage = new LabelsPage(Fixture.Page);
            await labelsPage.GetLabelsPageAutoTests1();
            await labelsPage.ClickCreateLabelBtn();
            var createLabelModal = labelsPage.GetCreateLabelModal();
            createLabelModal.Should().NotBeNull("Create Label modal should be visible after clicking Create Label button.");
        }

        [Test]
        public async Task T03_Labels_CreateLabelModal_View()
        {
            var expectedTitle = "Create Label";
            var labelsPage = new LabelsPage(Fixture.Page);
            await labelsPage.GetLabelsPageAutoTests1();
            await labelsPage.ClickCreateLabelBtn();
            var actualTitle = await labelsPage.GetCreateLabelTitle();
            var nameInput = labelsPage.GetCreateLabelNameInput();
            var selectedColor = labelsPage.GetCreateLabelColorSelected();
            var colorArrow = labelsPage.GetCreateLabelColorArrow();
            var cancelBtn = labelsPage.GetCreateLabelCancelBtn();
            var saveBtn = labelsPage.GetCreateLabelSaveBtn();
            var closeIcon = labelsPage.GetCreateLabelCloseIcon();
            actualTitle.Should().Be(expectedTitle, "Create Label modal title is not correct.");
            nameInput.Should().NotBeNull("Name input should be visible in Create Label modal.");
            selectedColor.Should().NotBeNull("Selected color should be visible in Create Label modal.");
            colorArrow.Should().NotBeNull("Color arrow should be visible in Create Label modal.");
            cancelBtn.Should().NotBeNull("Cancel button should be visible in Create Label modal.");
            saveBtn.Should().NotBeNull("Save button should be visible in Create Label modal.");
            closeIcon.Should().NotBeNull("Close icon should be visible in Create Label modal.");
        }

        [Test]
        public async Task T04_Labels_CreateLabelModal_EmptyFields()
        {
            var expectedNameError = "'Display Name' is required";
            var labelsPage = new LabelsPage(Fixture.Page);
            await labelsPage.GetLabelsPageAutoTests1();
            await labelsPage.ClickCreateLabelBtn();
            await labelsPage.ClickCreateLabelSaveBtn();
            var nameError = await labelsPage.GetCreateLabelNameError();
            nameError.Should().Contain(expectedNameError, "Name error message should be displayed when trying to save Label with empty Name.");
        }

        [Test]
        public async Task T05_Labels_CreateLabel()
        {
            var expectedName = "AutoTests Label 1";
            var labelsPage = new LabelsPage(Fixture.Page);
            await labelsPage.DeleteNewAutotestLabelFromNeo4j(expectedName); // Ensure the test Label does not already exist in the database before running the test
            await labelsPage.GetLabelsPageAutoTests1();
            var numberBefore = await labelsPage.GetGridTotalRecords();
            await labelsPage.ClickCreateLabelBtn();
            await labelsPage.GetCreateLabelNameInput().FillAsync(expectedName);
            await labelsPage.ClickCreateLabelSaveBtn();
            var leftMenuPage = new LeftMenuPage(Fixture.Page);
            await leftMenuPage.ClickLabelsIcon();
            var labelsPage2 = new LabelsPage(Fixture.Page);
            var numberAfter = await labelsPage2.GetGridTotalRecords();
            var labelNames = await labelsPage2.GetLabelNames();
            numberAfter.Should().Be(numberBefore + 1, "Total number of Labels should increase by 1 after creating a new Label.");
            labelNames.Should().Contain(expectedName, "Newly created Label should be present in the grid.");

            // Clean up - delete the test Label from the database after the test is completed
            await labelsPage2.DeleteNewAutotestLabelFromNeo4j(expectedName);
        }
    }
}
