using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightTests.PageObjectModel
{
    internal class LoginPage
    {
        private IPage _page;

        private ILocator _usernameInputElement => _page.Locator("#loginFrm_loginname");
        private ILocator _passwordInputElement => _page.Locator("#loginFrm_password");
        private ILocator _loginButtonElement => _page.GetByRole(AriaRole.Button, new() { Name = " Login" });
        private ILocator _loginErrorElement => _page.GetByText("× Error: Incorrect login or");
        private ILocator _continueRegisterElement => _page.GetByRole(AriaRole.Button, new() { Name = " Continue" });

        public LoginPage(IPage page)
        {
            _page = page;
        }

        public async Task InsertUsernameAsync(string username) => await _usernameInputElement.FillAsync(username);
        public async Task InsertPasswordAsync(string password) => await _passwordInputElement.FillAsync(password);
        public async Task ClickLoginButtonAsync() => await _loginButtonElement.ClickAsync();
        public async Task<bool> CheckIfLoginWasUnsucessfullAsync() => await _loginErrorElement.IsVisibleAsync();

        public async Task<RegisterPage> ClickContinueButtonAsync() 
        {
            await _continueRegisterElement.ClickAsync();
            Assert.That(_page.Url.EndsWith("account/create"), Is.True, "Register page should ends up with account/create");
            return new RegisterPage(_page);

        }

        public async Task<bool> CheckIfUserIsLoggedIn(string username) => await _page.GetByText("abced1", new() { Exact = true }).IsVisibleAsync();
    }
}
