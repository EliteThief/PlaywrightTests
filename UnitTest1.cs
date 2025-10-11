using Microsoft.Playwright;
using PlaywrightTests.PageObjectModel;

namespace PlaywrightTests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class Tests : PageTest
    {
        public record Person(string Username, string Name, string Password);

        [Test]
        public async Task InvalidLoginProvided()
        {
            HomePage homePage = new HomePage(Page);
            await Page.GotoAsync("https://automationteststore.com/");
            var loginPage = await homePage.NavigationBar.ClickLoginOrRegisterAsync();
            await loginPage.InsertUsernameAsync("dupa");
            await loginPage.InsertPasswordAsync("dupa");
            await loginPage.ClickLoginButtonAsync();
            Assert.That(await loginPage.CheckIfLoginWasUnsucessfullAsync(),Is.True,"Invalid credentials error should be visible");
        }

        [Test]
        public async Task LoginTest()
        {
            var person = new Person("ufo123", "abced1", "123ufo");

            HomePage homePage = new HomePage(Page);
            await Page.GotoAsync("https://automationteststore.com/");      
            var loginPage = await homePage.NavigationBar.ClickLoginOrRegisterAsync();
            await loginPage.InsertUsernameAsync(person.Username);
            await loginPage.InsertPasswordAsync(person.Password);
            await loginPage.ClickLoginButtonAsync();
            Assert.That(await loginPage.CheckIfLoginWasUnsucessfullAsync(), Is.True, "Invalid credentials error should be visible");
        }
    }
}
