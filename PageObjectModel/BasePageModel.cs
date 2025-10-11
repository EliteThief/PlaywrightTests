using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightTests.PageObjectModel
{
    internal class BasePageModel
    {
        private IPage Page;
        public NavigationBar NavigationBar;
        public BasePageModel(IPage page)
        {
            Page = page;
            NavigationBar = new NavigationBar(page);
        }
    }
}
