using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using RaagasBDD.Configuration;
using System;

namespace RaagasBDD.Drivers
{
    public sealed class BrowserDriverFactory
    {
        private readonly TestSettings settings;
        public BrowserDriverFactory(TestSettings settings)
        {
            this.settings = settings;
        }
        public IWebDriver Create()
        {
            var downloadDirectory = Path.Combine(
                settings.ResultDirectory,
                "Downloads");

            Directory.CreateDirectory(downloadDirectory);

            return settings.Browser.ToLowerInvariant() switch
            {
                "chrome" => CreateChromeDriver(downloadDirectory),
                "edge" => CreateEdgeDriver(downloadDirectory),
                _=> throw new NotSupportedException(
                    $"Browser '{settings.Browser}' is not supported.")
            };
            
        }
        public static IWebDriver CreateChromeDriver(
            string downloadDirectory)
        { 
            var options = new ChromeOptions();
            //options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--disable-extensions");

            options.AddUserProfilePreference("download.default_directory", downloadDirectory);
            options.AddUserProfilePreference("download.prompt_for_download", false);

            var driver = new ChromeDriver(options);
            ConfigureDriver(driver);

            return driver;
        }
        //create Edge driver
        public static IWebDriver CreateEdgeDriver(
            string downloadDirectory)
        {
            var options = new EdgeOptions();
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");

            options.AddUserProfilePreference("download.default_directory", downloadDirectory);
            options.AddUserProfilePreference("download.prompt_for_download", false);
            var driver = new EdgeDriver(options);
            ConfigureDriver(driver);
            return driver;
        }
        private static void ConfigureDriver(IWebDriver driver)
        {
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
        }
    }
}