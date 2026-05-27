using MetisPlaywright.Utils;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace MetisPlaywright.Pages
{
    public class ContextOverviewPage : BasePage
    {
        public ContextOverviewPage(IPage page) : base(page) { }

        private ILocator ContextOverviewTitle => Page.Locator("//h1[contains(text(),'Overview')]").First;
        private ILocator ContextName => Page.Locator("//div[@class='skeleton-wrapper ']/div/h1");
        private ILocator CustomerName => Page.Locator("//div[@class='skeleton-wrapper ']/p[contains(@class,'truncate')]");
        private ILocator PathfinderBtn => Page.Locator("//span[@class='leading-none']");
        private ILocator OptimizeBtn => Page.Locator("//button[normalize-space()='Optimize']");
        private ILocator DuplicateBtn => Page.Locator("//button[normalize-space()='Duplicate']");
        private ILocator PrintViewToggle => Page.Locator("//span[contains(@class,'e-switch-off')]");
        private ILocator QRCodeBtn => Page.Locator("//button[contains(@id,'qr-btn')]");
        private ILocator OpenContextBuilderBtn => Page.Locator("//button[contains(@title,'Context Builder')]");
        private ILocator OverviewTab => Page.Locator("//div[@class='skeleton-wrapper ']/span[normalize-space()='Overview']");
        private ILocator RequirementsTab => Page.Locator("//div[@class='skeleton-wrapper ']/span[normalize-space()='Requirements']");
        private ILocator ConsumablesTab => Page.Locator("//div[@class='skeleton-wrapper ']/span[normalize-space()='Consumables']");
        private ILocator AttachmentsTab => Page.Locator("//div[@class='skeleton-wrapper ']/span[normalize-space()='Attachments']");
        private ILocator TimelineTab => Page.Locator("//div[@class='skeleton-wrapper ']/span[normalize-space()='Timeline']");
        private ILocator StatusDropdown => Page.Locator("//label[normalize-space()='Status']/../following-sibling::div//span[@role='combobox']");
        private ILocator StatusDropdownValue => Page.Locator("//span[contains(@class,'e-input-value')]/div");
        private ILocator StatusDropdownArrow => Page.Locator("//label[normalize-space()='Status']/../following-sibling::div//span[contains(@class,'e-icons')]");
        private ILocator StatusDropdownOptionDraft => Page.Locator("//li[@data-value='Draft']");
        private ILocator StatusDropdownOptionPending => Page.Locator("//li[@data-value='Pending']");
        private ILocator StatusDropdownOptionInProgress => Page.Locator("//li[@data-value='InProgress']");
        private ILocator StatusDropdownOptionDelayed => Page.Locator("//li[@data-value='Delayed']");
        private ILocator StatusDropdownOptionCompleted => Page.Locator("//li[@data-value='Completed']");
        private ILocator DescriptionText => Page.Locator("//label[normalize-space()='Description']/../following-sibling::div/p");
        private ILocator DescriptionReadMoreLink => Page.Locator("//label[normalize-space()='Description']/../following-sibling::div/span");
        private ILocator StartDate => Page.Locator("//label[normalize-space()='Start Date']/following-sibling::div//span[@class='e-editable-value']");
        private ILocator StartDateEditIcon => Page.Locator("//label[normalize-space()='Start Date']/following-sibling::div//span[@title='Click to edit']");
        private ILocator Duration => Page.Locator("//label[normalize-space()='Duration']/following-sibling::div//span[@class='e-editable-value']");
        private ILocator DurationEditIcon => Page.Locator("//label[normalize-space()='Duration']/following-sibling::div//span[@title='Click to edit']");
        private ILocator EndDate => Page.Locator("//label[normalize-space()='End Date']/following-sibling::div//span[@class='e-editable-value']");
        private ILocator EndDateEditIcon => Page.Locator("//label[normalize-space()='End Date']/following-sibling::div//span[@title='Click to edit']");
        private ILocator ChildContextsSectionTitle => Page.Locator("//h1[normalize-space()='Child Contexts']");
        private ILocator SelectLabelDropdown => Page.Locator("//input[@placeholder='Select label']");
        private ILocator SelectLabelDropdownValue => Page.Locator("//input[@placeholder='Select label']/preceding-sibling::span//span");
        private ILocator SelectLabelDropdownArrow => Page.Locator("//input[@placeholder='Select label']/following-sibling::span[contains(@class,'e-icons')]");
        private ILocator SelectLabelDropdownOptionJob => Page.Locator("//li[@data-value='Job']");
        private ILocator CreateChildContextBtn => Page.Locator("//button[normalize-space()='Create Child Context']");
        private ILocator ChildContextsGrid => Page.Locator("//div[@class='e-content e-yscroll']");
        private ILocator ContextFieldsSectionTitle => Page.Locator("//h2[normalize-space()='Context Fields']");
        private ILocator ContextFieldsEditBtn => Page.Locator("//button[normalize-space()='Edit']");
        private ILocator ContextFieldsEmptyText => Page.Locator("//h2[normalize-space()='Context Fields']/../following-sibling::div//p/strong");
        private ILocator ValidationBtn => Page.Locator("//button[contains(@class,'bottom')]");



        public async Task GetContextOverviewPage(string contextName)
        {
            var dashboardPage = new DashboardPage(Page);
            await dashboardPage.GetDashboardPageAutoTests1();
            await dashboardPage.ClickGridAutoTestsContext1(contextName);
            await ContextOverviewTitle.WaitForAsync();
        }
        public async Task<string> GetContextOverviewTitle()
        {
            await ContextOverviewTitle.WaitForAsync();
            return (await ContextOverviewTitle.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetContextNameLocator() => ContextName;
        public async Task<string> GetContextName()
        {
            return (await ContextName.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetCustomerNameLocator() => CustomerName;
        public async Task<string> GetCustomerName()
        {
            return (await CustomerName.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetPathfinderBtn() => PathfinderBtn;
        public async Task ClickPathfinderBtn()
        {
            await PathfinderBtn.ClickAsync();
        }
        public ILocator GetOptimizeBtn() => OptimizeBtn;
        public async Task ClickOptimizeBtn()
        {
            await OptimizeBtn.ClickAsync();
        }
        public ILocator GetDuplicateBtn() => DuplicateBtn;
        public async Task ClickDuplicateBtn()
        {
            await DuplicateBtn.ClickAsync();
        }
        public ILocator GetPrintViewToggle() => PrintViewToggle;
        public async Task ClickPrintViewToggle()
        {
            await PrintViewToggle.ClickAsync();
        }
        public ILocator GetQRCodeBtn() => QRCodeBtn;
        public async Task ClickQRCodeBtn()
        {
            await QRCodeBtn.ClickAsync();
        }
        public ILocator GetOpenContextBuilderBtn() => OpenContextBuilderBtn;
        public async Task ClickOpenContextBuilderBtn()
        {
            await OpenContextBuilderBtn.ClickAsync();
        }
        public ILocator GetOverviewTab() => OverviewTab;
        public async Task ClickOverviewTab()
        {
            await OverviewTab.ClickAsync();
        }
        public ILocator GetRequirementsTab() => RequirementsTab;
        public async Task ClickRequirementsTab()
        {
            await RequirementsTab.ClickAsync();
        }
        public ILocator GetConsumablesTab() => ConsumablesTab;
        public async Task ClickConsumablesTab()
        {
            await ConsumablesTab.ClickAsync();
        }
        public ILocator GetAttachmentsTab() => AttachmentsTab;
        public async Task ClickAttachmentsTab()
        {
            await AttachmentsTab.ClickAsync();
        }
        public ILocator GetTimelineTab() => TimelineTab;
        public async Task ClickTimelineTab()
        {
            await TimelineTab.ClickAsync();
        }
        public ILocator GetStatusDropdownLocator() => StatusDropdown;
        public ILocator GetStatusDropdownValueLocator() => StatusDropdownValue;
        public async Task<string> GetStatusDropdownValueText()
        {
            return (await StatusDropdownValue.TextContentAsync()) ?? string.Empty;
        }
        public async Task ClickStatusDropdownArrow()
        {
            await StatusDropdownArrow.ClickAsync();
        }
        public async Task ClickStatusDropdownOptionDraft()
        {
            await ClickStatusDropdownArrow();
            await StatusDropdownOptionDraft.ClickAsync();
        }
        public async Task ClickStatusDropdownOptionPending()
        {
            await ClickStatusDropdownArrow();
            await StatusDropdownOptionPending.ClickAsync();
        }
        public async Task ClickStatusDropdownOptionInProgress()
        {
            await ClickStatusDropdownArrow();
            await StatusDropdownOptionInProgress.ClickAsync();
        }
        public async Task ClickStatusDropdownOptionDelayed()
        {
            await ClickStatusDropdownArrow();
            await StatusDropdownOptionDelayed.ClickAsync();
        }
        public async Task ClickStatusDropdownOptionCompleted()
        {
            await ClickStatusDropdownArrow();
            await StatusDropdownOptionCompleted.ClickAsync();
        }
        public ILocator GetDescriptionTextLocator() => DescriptionText;
        public async Task<string> GetDescriptionText()
        {
            return (await DescriptionText.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetDescriptionReadMoreLink() => DescriptionReadMoreLink;
        public async Task ClickDescriptionReadMoreLink()
        {
            await DescriptionReadMoreLink.ClickAsync();
        }
        public ILocator GetStartDateLocator() => StartDate;
        public async Task<string> GetStartDate()
        {
            return (await StartDate.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetStartDateEditIcon() => StartDateEditIcon;
        public async Task ClickStartDateEditIcon()
        {
            await StartDateEditIcon.ClickAsync();
        }
        public ILocator GetDurationLocator() => Duration;
        public async Task<string> GetDuration()
        {
            return (await Duration.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetDurationEditIcon() => DurationEditIcon;
        public async Task ClickDurationEditIcon()
        {
            await DurationEditIcon.ClickAsync();
        }
        public ILocator GetEndDateLocator() => EndDate;
        public async Task<string> GetEndDate()
        {
            return (await EndDate.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetEndDateEditIcon() => EndDateEditIcon;
        public async Task ClickEndDateEditIcon()
        {
            await EndDateEditIcon.ClickAsync();
        }
        public ILocator GetChildContextsSectionTitle() => ChildContextsSectionTitle;
        public async Task<string> GetChildContextsSectionTitleText()
        {
            return (await ChildContextsSectionTitle.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetSelectLabelDropdown() => SelectLabelDropdown;
        public ILocator GetSelectLabelDropdownValueLocator() => SelectLabelDropdownValue;
        public async Task<string> GetSelectLabelDropdownValueText()
        {
            return (await SelectLabelDropdownValue.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetSelectLabelDropdownArrow() => SelectLabelDropdownArrow;
        public async Task ClickSelectLabelDropdownArrow()
        {
            await SelectLabelDropdownArrow.ClickAsync();
        }
        public async Task ClickSelectLabelDropdownOptionJob()
        {
            await ClickSelectLabelDropdownArrow();
            await SelectLabelDropdownOptionJob.ClickAsync();
        }
        public ILocator GetCreateChildContextBtn() => CreateChildContextBtn;
        public async Task ClickCreateChildContextBtn()
        {
            await CreateChildContextBtn.ClickAsync();
        }
        public ILocator GetChildContextsGrid() => ChildContextsGrid;

        public ILocator GetContextFieldsSectionTitle() => ContextFieldsSectionTitle;
        public async Task<string> GetContextFieldsSectionTitleText()
        {
            return (await ContextFieldsSectionTitle.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetContextFieldsEditBtn() => ContextFieldsEditBtn;
        public async Task ClickContextFieldsEditBtn()
        {
            await ContextFieldsEditBtn.ClickAsync();
        }
        public ILocator GetContextFieldsEmptyTextLocator() => ContextFieldsEmptyText;
        public async Task<string> GetContextFieldsEmptyText()
        {
            return (await ContextFieldsEmptyText.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetValidationBtn() => ValidationBtn;
        public async Task ClickValidationBtn()
        {
            await ValidationBtn.ClickAsync();

        }
    }
}
