using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace RaagasBDD.Configuration
{
    public class TestSettings
    {
        public string TestEnvironment { get; set; }

        public string Browser { get; set; }
        public string BaseUrl { get; set; }
        public int ImplicitWait { get; set; }
        public int ExplicitWait { get; set; }
        public bool Headless { get; set; }
        public bool ScreenshotOnEachStep { get; set; }
        public bool ScreenshotOnFailure { get; set; }

        private static TestSettings _instance;
        private static readonly object _lock = new();

        public static TestSettings Load()
        {
            if (_instance != null)
                return _instance;

            lock (_lock)
            {
                if (_instance == null)
                {
                    var configuration = new ConfigurationBuilder()
                        .SetBasePath(AppContext.BaseDirectory)
                        .AddJsonFile(
                            "Configuration/config.json",
                            optional: false,
                            reloadOnChange: true)
                        .Build();

                    _instance = new TestSettings
                    {
                        TestEnvironment = System.Environment.GetEnvironmentVariable("TEST_ENV")
                            ?? configuration["TestSettings:Environment"],   

                        Browser = Environment.GetEnvironmentVariable("BROWSER")
                            ?? configuration["TestSettings:Browser"],
                        BaseUrl = configuration["TestSettings:BaseUrl"],
                        ImplicitWait = int.TryParse(
                            configuration["TestSettings:ImplicitWait"], out var iw) ? iw : 5,

                        ExplicitWait = int.TryParse(
                            configuration["TestSettings:ExplicitWait"], out var ew) ? ew : 20,

                        Headless = bool.TryParse(
                            configuration["TestSettings:Headless"], out var hl) && hl,

                        ScreenshotOnEachStep = bool.TryParse(
                            configuration["TestSettings:ScreenshotOnEachStep"], out var ss) && ss,

                        ScreenshotOnFailure = bool.TryParse(
                            configuration["TestSettings:ScreenshotOnFailure"], out var sf) && sf
                    };
                }
            }

            return _instance;
        }
    }
}
