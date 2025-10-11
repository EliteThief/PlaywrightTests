using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightTests.PageObjectModel
{
    internal class RegisterPage
    {
        private IPage _page;
        private ILocator firstNameInputElement;
        private ILocator lastNameInputElement;
        private ILocator emailInputElement;
        private ILocator telephoneInputElement;
        private ILocator faxInputElement;
        private ILocator companyInputElement;


        public RegisterPage(IPage page)
        {
            _page = page;
        }
    }
}
