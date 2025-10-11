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

        Person person;
        [SetUp]
        public async Task SetupMethodAsync()
        {
            await Context.Tracing.StartAsync(new()
            {
                Title = $"{TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name}",
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });

            person = new Person(
                Environment.GetEnvironmentVariable("USERNAME"),
                Environment.GetEnvironmentVariable("NAME"),
                Environment.GetEnvironmentVariable("PASSWORD")
           );
            Console.WriteLine(person);

        }

        [TearDown]
        public async Task TearDown()
        {
            await Context.Tracing.StopAsync(new()
            {
                Path = Path.Combine(
                    TestContext.CurrentContext.WorkDirectory,
                    "playwright-report",
                    $"{TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name}.zip"
                )
            });

            Console.WriteLine(Path.Combine(
                    TestContext.CurrentContext.WorkDirectory,
                    "playwright-report",
                    $"{TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name}.zip"
                ));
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
