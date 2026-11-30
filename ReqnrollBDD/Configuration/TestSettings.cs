using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace RaagasBDD.Configuration
{
    public class TestSettings
    {
        public string TestEnvironment { get; init; } = string.Empty;
        public string Browser { get; init; } = string.Empty;
        public string BaseUrl { get; init; } = string.Empty;
        public int ImplicitWait { get; init; }
        public int ExplicitWait { get; init; }
        public bool Headless { get; init; }
        public bool ScreenshotOnEachStep { get; init; }
        public bool ScreenshotOnFailure { get; init; }
        public string TestResultFolder { get; init; } = string.Empty;
        public string TestResultsPath { get; init; } = string.Empty;

        private static TestSettings _instance;
        private static readonly object _lock = new();

        public string ResultDirectory =>
            Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    TestResultsPath,
                    TestResultFolder,
                    DateTime.Now.ToString("MMMM"),
                    DateTime.Now.ToString("yyyy-MM-dd")));


        public static TestSettings Load()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile(
                    "Configuration/config.json",
                    optional: false,
                    reloadOnChange: true)
                .Build();

            var environment = GetRequiredValue(
                configuration,
                "TestSettings:Environment"
                );
            var baseUrl = GetRequiredValue(
                configuration,
                $"TestSettings:BaseUrl:{environment}"
                );
            //TestResultPath
            var testResultsPath = GetRequiredValue(
                configuration,
                "TestSettings:TestResultsPath"
                );
            //TestResultsFolder
            var testResultsFolder = GetRequiredValue(
                configuration,
                "TestSettings:TestResultsFolder"
                );
            var browser = GetRequiredValue(
                configuration,
                "TestSettings:Browser"
                );
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out _))
            {
                throw new InvalidOperationException(
                    $"Invalid BaseUrl configuration value for environment '{environment}': {baseUrl}");
            }

            var settings = new TestSettings
            {
                TestEnvironment = environment,
                Browser = browser,
                BaseUrl = baseUrl,
                ImplicitWait = GetRequiredInt(configuration, "TestSettings:ImplicitWait"),
                ExplicitWait = GetRequiredInt(configuration, "TestSettings:ExplicitWait"),
                Headless = GetRequiredBool(configuration, "TestSettings:Headless"),
                ScreenshotOnEachStep = GetRequiredBool(configuration, "TestSettings:ScreenshotOnEachStep"),
                ScreenshotOnFailure = GetRequiredBool(configuration, "TestSettings:ScreenshotOnFailure"),
                TestResultsPath = testResultsPath,
                TestResultFolder = testResultsFolder
            };

            Directory.CreateDirectory(settings.ResultDirectory);
            return settings;
        }
        public static string GetRequiredValue(IConfiguration configuration, string key)
        {
            var value = configuration[key];
            if (string.IsNullOrEmpty(value))
            {
                throw new InvalidOperationException($"Missing required configuration value for key: {key}");
            }
            return value;
        }

        public static int GetRequiredInt(IConfiguration configuration, string key)
        {
            var value = GetRequiredValue(configuration, key);
            if (!int.TryParse(value, out var parsedValue))
            {
                throw new InvalidOperationException($"Invalid integer configuration value for key '{key}': {value}");
            }
            return parsedValue;
        }

        public static bool GetRequiredBool(IConfiguration configuration, string key)
        {
            var value = GetRequiredValue(configuration, key);
            if (!bool.TryParse(value, out var parsedValue))
            {
                throw new InvalidOperationException($"Invalid boolean configuration value for key '{key}': {value}");
            }
            return parsedValue;
        }
    }
}
