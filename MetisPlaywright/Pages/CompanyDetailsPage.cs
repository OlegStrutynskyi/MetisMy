using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using System.Collections.Generic;

namespace MetisPlaywright.Pages
{
    public class CompanyDetailsPage : BasePage
    {
        public CompanyDetailsPage(IPage page) : base(page)
        {
        }

        private ILocator PageTitle => Page.Locator("//h1").First;
        private ILocator CompanyNameInput => Page.Locator("//label[normalize-space()='Customer Name']/following-sibling::span/input");
        private ILocator CompanyNameError => Page.Locator("//label[normalize-space()='Customer Name']/following-sibling::div");
        private ILocator IndustryDropdown => Page.Locator("//label[normalize-space()='Industry']/following-sibling::span/span");
        private ILocator IndustryError => Page.Locator("//label[normalize-space()='Industry']/following-sibling::div");
        //private ILocator DropdownOptions => Page.Locator("//div[@role='dialog']//li"); //moved to BasePage
        private ILocator BusinessTypeDropdown => Page.Locator("//label[normalize-space()='Business Type']/following-sibling::span/span");
        private ILocator CountryDropdown => Page.Locator("//label[normalize-space()='Country']/following-sibling::span/span");


        private ILocator SaveBtn => Page.Locator("//button[normalize-space()='Save']");




        public async Task GetCreateNewCustomerPageAutoTests1()
        {
            var leftMenu = new LeftMenuPage(Page);
            await leftMenu.GetLeftMenuPageAutoTests1();
            await leftMenu.ClickCustomerAccountsIcon();
            var customerAccountsPage = new CustomerAccountsPage(Page);
            await customerAccountsPage.ClickCreateCustomerAccountBtn();
            await PageTitle.WaitForAsync();
            await Expect(PageTitle).ToHaveTextAsync("Create New Customer Account");
        }
        public async Task<string> GetPageTitle()
        {
            await PageTitle.WaitForAsync();
            return (await PageTitle.TextContentAsync()) ?? string.Empty;
        }
        public ILocator GetCustomerNameInput()
        {
            return CompanyNameInput;
        }
        public async Task<string> GetCustomerNameError()
        {
            return (await CompanyNameError.TextContentAsync()) ?? string.Empty;
        }
        public async Task ClickIndustryDropdown() => await IndustryDropdown.ClickAsync();
        public async Task<string> GetIndustryError()
        {
            return (await IndustryError.TextContentAsync()) ?? string.Empty;
        }
        public async Task<List<string>> GetIndustryDropdownOptions()
        {
            await ClickIndustryDropdown();
            return await GetDropdownOptions();
        }        
        public async Task SelectIndustryOptionRandomly()
        {
            await ClickIndustryDropdown();
            await SelectDropdownOptionRandomly();
        }
        public async Task ClickBusinessTypeDropdown() => await BusinessTypeDropdown.ClickAsync();
        public async Task<List<string>> GetBusinessTypeDropdownOptions()
        {
            await ClickBusinessTypeDropdown();
            return await GetDropdownOptions();
        }
        public async Task SelectBusinessTypeOptionRandomly()
        {
            await ClickBusinessTypeDropdown();
            await SelectDropdownOptionRandomly();
        }
        public async Task ClickCountryDropdown() => await CountryDropdown.ClickAsync();
        public async Task<List<string>> GetCountryDropdownOptions()
        {
            await ClickCountryDropdown();
            return await GetDropdownOptions();
        }
        public async Task SelectCountryOptionRandomly()
        {
            await ClickCountryDropdown();
            await SelectDropdownOptionRandomly();
        }


        public async Task ClickSaveBtn() => await SaveBtn.ClickAsync();
    }
}
