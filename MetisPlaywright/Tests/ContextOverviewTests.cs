using FluentAssertions;
using MetisPlaywright.Pages;
using MetisPlaywright.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace MetisPlaywright.Tests
{
    public class ContextOverviewTests : BaseTest
    {
        [Test]
        public async Task T01_ContextOverview_DefaultView()
        {
            var expectedTitle = "Context Overview";
            var expectedContextName = $"{Config.AutoTestsContext1}";
            var expectedCustomerName = $"{Config.AutoTestsCustomer1}";
            var contextOverviewPage = new ContextOverviewPage(Fixture.Page);
            await contextOverviewPage.GetContextOverviewPage(expectedContextName);
            var actualTitle = await contextOverviewPage.GetContextOverviewTitle();
            var actualContextName = await contextOverviewPage.GetContextName();
            var actualCustomerName = await contextOverviewPage.GetCustomerName();
            var pathfinderBtn = contextOverviewPage.GetPathfinderBtn();
            var optimizeBtn = contextOverviewPage.GetOptimizeBtn();
            var duplicateBtn = contextOverviewPage.GetDuplicateBtn();
            var printViewToggle = contextOverviewPage.GetPrintViewToggle();
            var qrCodeBtn = contextOverviewPage.GetQRCodeBtn();
            var openContextBuilderBtn = contextOverviewPage.GetOpenContextBuilderBtn();
            var overviewTab = contextOverviewPage.GetOverviewTab();
            var requirementsTab = contextOverviewPage.GetRequirementsTab();
            var consumablesTab = contextOverviewPage.GetConsumablesTab();
            var attachmentsTab = contextOverviewPage.GetAttachmentsTab();
            var timelineTab = contextOverviewPage.GetTimelineTab();
            var statusDropdown = contextOverviewPage.GetStatusDropdownLocator();
            var descriptionText = contextOverviewPage.GetDescriptionTextLocator();
            var startDate = contextOverviewPage.GetStartDateLocator();
            var duration = contextOverviewPage.GetDurationLocator();
            var endDate = contextOverviewPage.GetEndDateLocator();
            var selectLabelDropdown = contextOverviewPage.GetSelectLabelDropdown();
            var createChildContextBtn = contextOverviewPage.GetCreateChildContextBtn();
            var childContextsGrid = contextOverviewPage.GetChildContextsGrid();
            var contextFieldsgTitle = contextOverviewPage.GetContextFieldsSectionTitle();
            var contextFieldsEditBtn = contextOverviewPage.GetContextFieldsEditBtn();
            var validationBtn = contextOverviewPage.GetValidationBtn();
            actualTitle.Should().Be(expectedTitle, "The page title is not correct.");
            actualContextName.Should().Be(expectedContextName, "The context name in the overview is not correct.");
            actualCustomerName.Should().Be(expectedCustomerName, "The customer name in the overview is not correct.");
            pathfinderBtn.Should().NotBeNull("Pathfinder button should be visible.");
            optimizeBtn.Should().NotBeNull("Optimize button should be visible.");
            duplicateBtn.Should().NotBeNull("Duplicate button should be visible.");
            printViewToggle.Should().NotBeNull("Print view toggle should be visible.");
            qrCodeBtn.Should().NotBeNull("QR code button should be visible.");
            openContextBuilderBtn.Should().NotBeNull("Open context builder button should be visible.");
            overviewTab.Should().NotBeNull("Overview tab should be visible.");
            requirementsTab.Should().NotBeNull("Requirements tab should be visible.");
            consumablesTab.Should().NotBeNull("Consumables tab should be visible.");
            attachmentsTab.Should().NotBeNull("Attachments tab should be visible.");
            timelineTab.Should().NotBeNull("Timeline tab should be visible.");
            statusDropdown.Should().NotBeNull("Status dropdown should be visible.");
            descriptionText.Should().NotBeNull("Description text should be visible.");
            startDate.Should().NotBeNull("Start date should be visible.");
            duration.Should().NotBeNull("Duration should be visible.");
            endDate.Should().NotBeNull("End date should be visible.");
            selectLabelDropdown.Should().NotBeNull("Select label dropdown should be visible.");
            createChildContextBtn.Should().NotBeNull("Create child context button should be visible.");
            childContextsGrid.Should().NotBeNull("Child contexts grid should be visible.");
            contextFieldsgTitle.Should().NotBeNull("Context fields section title should be visible.");
            contextFieldsEditBtn.Should().NotBeNull("Context fields edit button should be visible.");
            validationBtn.Should().NotBeNull("Validation button should be visible.");
        }
    }
}
