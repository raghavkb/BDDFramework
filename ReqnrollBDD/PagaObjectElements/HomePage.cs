using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqnrollBDD.PagaObjectElements
{
    public class HomePage
    {
        public static By cards = By.XPath("//div[contains(@class,'card mt-4')]");
        public static By banner = By.ClassName("banner-image");

    }
}
