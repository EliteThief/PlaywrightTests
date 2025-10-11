using Microsoft.Playwright;


namespace PlaywrightTests.PageObjectModel
{
    internal class NavigationBar
    {
        private IPage Page { get; set; }

        private ILocator _menuSpecialsElement => Page.GetByRole(AriaRole.Link, new() { Name = "  Specials" });
        private ILocator _menuAccountElement => Page.GetByRole(AriaRole.Link, new() { Name = "  Account" });
        private ILocator _menuCartElement => Page.GetByRole(AriaRole.Link, new() { Name = "  Cart" });
        private ILocator _menuCheckoutElement => Page.GetByRole(AriaRole.Link, new() { Name = "  Checkout" });
        private ILocator _searchKeywordsElement => Page.GetByRole(AriaRole.Textbox, new() { Name = "Search Keywords" });
        private ILocator _searchButtonElement => Page.GetByTitle("Go");
        private ILocator _loginOrRegisterElement => Page.GetByRole(AriaRole.Link, new() { Name = "Login or register" });

        public NavigationBar(IPage page)
        {
            Page = page;
        }

        public async Task ClickSpecialsAsync(LocatorClickOptions? options = null) =>  await _menuSpecialsElement.ClickAsync(options);
        public async Task ClickAccountAsync(LocatorClickOptions? options = null) => await _menuAccountElement.ClickAsync(options);
        public async Task ClickCartAsync(LocatorClickOptions? options = null) => await _menuCartElement.ClickAsync(options);
        public async Task ClickCheckoutAsync(LocatorClickOptions? options = null) => await _menuCheckoutElement.ClickAsync(options);
        public async Task<LoginPage> ClickLoginOrRegisterAsync(LocatorClickOptions? options = null)
        {
             await _loginOrRegisterElement.ClickAsync(options);
            Assert.That(Page.Url.EndsWith("login"), Is.True, "Url Page is not ending with login");
            return new LoginPage(Page);

        }

        public async Task FillTextIntoSearchKeywordsAsync(string searchText, LocatorFillOptions? options = null) => await _searchKeywordsElement.FillAsync(searchText, options);
        public async Task ClickSearchKeywordsAsync(LocatorClickOptions? options = null) => await _searchButtonElement.ClickAsync(options);
    }
}
