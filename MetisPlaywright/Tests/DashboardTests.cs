using Azure;
using FluentAssertions;
using MetisPlaywright.Pages;
using MetisPlaywright.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace MetisPlaywright.Tests
{
    public class DashboardTests : BaseTest
    {
        [Test]
        public async Task T01_Dashboard_DefaultView()
        {
            var expectedTitle = $"{Config.DefaultCoreLabel}s Dashboard";
            var expectedMessage = "No context records";
            var dashboardPage = new DashboardPage(Fixture.Page);
            await dashboardPage.GetDashboardPageAutoTestsEmpty();
            var actualTitle = await dashboardPage.GetDashboardTitle();
            var totalCounter = dashboardPage.GetTotalCounter();
            var inProgressCounter = dashboardPage.GetInProgressCounter();
            var delayedCounter = dashboardPage.GetDelayedCounter();
            var completedCounter = dashboardPage.GetCompletedCounter();
            var allTab = dashboardPage.GetAllTab();
            var inProgressTab = dashboardPage.GetInProgressTab();
            var delayedTab = dashboardPage.GetDelayedTab();
            var completedTab = dashboardPage.GetCompletedTab();
            var archivedTab = dashboardPage.GetArchivedTab();
            var showChildrenBtn = dashboardPage.GetShowChildrenBtn();
            var actualMessage = await dashboardPage.GetGridEmptyMessage();
            actualTitle.Should().Be(expectedTitle, "The Dashboard title is not correct.");
            totalCounter.Should().NotBeNull("Total counter is not visible on the Dashboard.");
            inProgressCounter.Should().NotBeNull("In Progress counter is not visible on the Dashboard.");
            delayedCounter.Should().NotBeNull("Delayed counter is not visible on the Dashboard.");
            completedCounter.Should().NotBeNull("Completed counter is not visible on the Dashboard.");
            allTab.Should().NotBeNull("All tab is not visible on the Dashboard.");
            inProgressTab.Should().NotBeNull("In Progress tab is not visible on the Dashboard.");
            delayedTab.Should().NotBeNull("Delayed tab is not visible on the Dashboard.");
            completedTab.Should().NotBeNull("Completed tab is not visible on the Dashboard.");
            archivedTab.Should().NotBeNull("Archived tab is not visible on the Dashboard.");
            showChildrenBtn.Should().NotBeNull("Show Children button is not visible on the Dashboard.");
            actualMessage.Should().Be(expectedMessage, "The message for empty grid is not correct.");
        }

        [Test]
        public async Task T02_Dashboard_CheckRecordsCount_EmptyGrid()
        {
            var expectedCount = 0;
            var dashboardPage = new DashboardPage(Fixture.Page);
            await dashboardPage.GetDashboardPageAutoTestsEmpty();
            var totalValue = await dashboardPage.GetTotalCounterValue();
            var inProgressValue = await dashboardPage.GetInProgressCounterValue();
            var delayedValue = await dashboardPage.GetDelayedCounterValue();
            var completedValue = await dashboardPage.GetCompletedCounterValue();
            var contextNamesCount = await dashboardPage.GetGridContextNamesAllCount();            
            var totalItems = await dashboardPage.GetGridTotalRecords();
            totalValue.Should().Be(expectedCount, "Total counter value should be 0 for an empty grid.");
            inProgressValue.Should().Be(expectedCount, "In Progress counter value should be 0 for an empty grid.");
            delayedValue.Should().Be(expectedCount, "Delayed counter value should be 0 for an empty grid.");
            completedValue.Should().Be(expectedCount, "Completed counter value should be 0 for an empty grid.");
            totalItems.Should().Be(contextNamesCount, "Total number of records should match the count of context names.");
            totalItems.Should().Be(0, "Total number of records should be 0 for an empty grid.");
        }

        [Test]
        public async Task T03_Dashboard_CheckRecordsCount_NonEmptyGrid()
        {
            var dashboardPage = new DashboardPage(Fixture.Page);
            await dashboardPage.GetDashboardPageAutoTests1();
            var totalValue = await dashboardPage.GetTotalCounterValue();
            var contextNamesCount = await dashboardPage.GetGridContextNamesAllCount();
            var totalItems = await dashboardPage.GetGridTotalRecords();
            totalValue.Should().BeGreaterThan(0, "Total counter value should be greater than 0 for a non-empty grid.");
            totalItems.Should().Be(contextNamesCount, "Total number of records should match the count of context names.");
            totalItems.Should().BeGreaterThan(0, "Total number of records should be greater than 0 for a non-empty grid.");
        }

    }
}
