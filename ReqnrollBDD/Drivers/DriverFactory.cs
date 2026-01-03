using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using RaagasBDD.Configuration;
using System;

namespace RaagasBDD.Drivers
{
    public static class DriverFactory
    {
        [ThreadStatic]
        private static IWebDriver _driver;

        public static IWebDriver Driver =>
            _driver ?? throw new InvalidOperationException(
                "WebDriver is not initialized. Call InitDriver() first.");

        public static void InitDriver()
        {
            if (_driver != null)
                return;

            var settings = TestSettings.Load();

            switch (settings.Browser.ToLower())
            {
                case "chrome":
                    InitChromeDriver(settings);
                    break;

                default:
                    throw new NotSupportedException(
                        $"Browser '{settings.Browser}' is not supported.");
            }

            _driver.Navigate().GoToUrl(settings.BaseUrl);

            _driver.Manage().Timeouts().ImplicitWait =
                TimeSpan.FromSeconds(settings.ImplicitWait);
        }

        private static void InitChromeDriver(TestSettings settings)
        {
            var options = new ChromeOptions();

            if (settings.Headless)
            {
                options.AddArgument("--headless=new");
                options.AddArgument("--window-size=1920,1080");
            }
            else
            {
                options.AddArgument("--start-maximized");
            }

            options.AddArgument("--incognito");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            _driver = new ChromeDriver(options);
        }

        public static void QuitDriver()
        {
            try
            {
                _driver?.Quit();
            }
            catch (WebDriverException)
            {
                // ignore shutdown errors
            }
            finally
            {
                _driver = null;
            }
        }
    }
}