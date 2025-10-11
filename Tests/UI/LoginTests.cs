using DotNetEnv;
using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using PlaywrightTests.PageObjectModel;
using System.Net;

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


        [Test]
        public async Task SelectFiler()
        {
            string filePath = Path.Combine(Path.GetFullPath("Trash"),"TextFile1.txt");
            await Page.GotoAsync("https://automationtesting.co.uk/fileupload.html");
            //await Page.SetInputFilesAsync("#fileToUpload", filePath);
            var fileChooser = await Page.RunAndWaitForFileChooserAsync(async () =>
            {
                await Page.GetByRole(AriaRole.Button, new() { Name = "Choose File" }).ClickAsync();
            });
            await fileChooser.SetFilesAsync(filePath);

            var response = await Page.RunAndWaitForResponseAsync(() =>
            {
                return Page.GetByRole(AriaRole.Button, new() { Name = "submit" }).ClickAsync();
            }, Page.Url);
            Assert.That(response.Status, Is.EqualTo(200));
        }   

        [Test]
        public async Task DownloadFile()
        {
            string fileDirectory = Path.Combine(Path.GetFullPath("Trash"));
            await Page.GotoAsync("https://the-internet.herokuapp.com/download");
            var downloadedFile = await Page.RunAndWaitForDownloadAsync(() =>
            {
                return Page.GetByRole(AriaRole.Link, new () { Name = "sm.jpg" }).ClickAsync();
            });
            var downloadedFilePath = Path.Combine(fileDirectory, downloadedFile.SuggestedFilename);
            await downloadedFile.SaveAsAsync(downloadedFilePath);
            Assert.That(Path.Exists(downloadedFilePath), Is.True);
        }
    }
}
