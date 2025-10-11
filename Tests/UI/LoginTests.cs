using DotNetEnv;
using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using PlaywrightTests.PageObjectModel;

namespace PlaywrightTests.Tests.UI
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class Tests : PageTest
    {
        public record Person(string Username, string Name, string Password);
    

        [SetUp]
        public void SetupMethod()
        {
           string username = Environment.GetEnvironmentVariable("Username");
           string boo = Environment.GetEnvironmentVariable("Boo");

            Console.WriteLine(boo);
        }

        [Test]
        public async Task InvalidLoginProvided()
        {
            HomePage homePage = new HomePage(Page);
            await Page.GotoAsync("https://automationteststore.com/");
            var loginPage = await homePage.NavigationBar.ClickLoginOrRegisterAsync();
            await loginPage.InsertUsernameAsync("dupa");
            await loginPage.InsertPasswordAsync("dupa");
            await loginPage.ClickLoginButtonAsync();
            Assert.That(await loginPage.CheckIfLoginWasUnsucessfullAsync(), Is.True, "Invalid credentials error should be visible");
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
            Assert.That(await loginPage.CheckIfUserIsLoggedIn(person.Name), Is.True, "User is not logged in");
        }
    }
}
