using MetisPlaywright.Fixtures;
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;

namespace MetisPlaywright.Tests
{
    public class BaseTest
    {
        protected PlaywrightFixture Fixture { get; private set; }

        [SetUp]
        public async Task SetUp()
        {
            Fixture = new PlaywrightFixture();
            await Fixture.InitializeAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            if (Fixture != null)
            {
                await Fixture.DisposeAsync();
                Fixture = null;
            }
        }

        public static async Task ExpectVisibleAsync(ILocator locator, string message)
        {
            try
            {
                await Expect(locator).ToBeVisibleAsync();
            }
            catch
            {
                throw new Exception(message);
            }
        }
    }
}
