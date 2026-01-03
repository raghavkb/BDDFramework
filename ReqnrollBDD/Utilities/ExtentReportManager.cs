using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.IO;

namespace ReqnrollBDD.Utilities
{
    public sealed class ExtentReportManager
    {
        private static ExtentReports _extent;
        private static readonly object _lock = new();

        static ExtentReportManager()
        {
            GetExtent();
        }


        public static ExtentReports GetExtent()
        {
            if (_extent != null)
                return _extent;

            lock (_lock)
            {
                _extent ??= CreateExtentInstance();
            }

            return _extent;
        }

        private static ExtentReports CreateExtentInstance()
        {
            string projectDir = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));

            string reportDir = Path.Combine(
                projectDir,
                "TestResults");

            Directory.CreateDirectory(reportDir);

            string reportFile = Path.Combine(
                reportDir,
                $"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");

            var sparkReporter = new ExtentSparkReporter(reportFile);

            // ✅ Custom JS injection
            sparkReporter.Config.JS = GetCustomJavaScript();
            sparkReporter.Config.DocumentTitle = "Automation Test Report";
            sparkReporter.Config.ReportName = "Reqnroll Selenium C# Report";
            sparkReporter.Config.Theme =
                AventStack.ExtentReports.Reporter.Config.Theme.Standard;

            var extent = new ExtentReports();
            extent.AttachReporter(sparkReporter);

            extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
            extent.AddSystemInfo("Framework", "Reqnroll + Selenium C#");
            extent.AddSystemInfo("Machine", Environment.MachineName);

            return extent;
        }

        public static void Flush()
        {
            _extent?.Flush();
        }

        private static string GetCustomJavaScript()
        {
            return @"
document.addEventListener('DOMContentLoaded', function () {

    document.querySelectorAll('span').forEach(function (el) {
        const text = el.textContent.trim();
        if (text.endsWith('ms')) {
            const ms = parseFloat(text.replace('ms', ''));
            if (!isNaN(ms)) {
                const min = Math.floor(ms / 60000);
                const sec = Math.floor((ms % 60000) / 1000);
                el.textContent = `${min} min ${sec} sec`;
            }
        }
    });

    const canvas = document.getElementById('timeline');
    if (canvas) {
        const ctx = canvas.getContext('2d');
        const originalFillText = ctx.fillText;

        ctx.fillText = function (text, x, y) {
            if (!isNaN(text)) {
                const ms = parseFloat(text);
                if (!isNaN(ms)) {
                    const min = Math.floor(ms / 60000);
                    const sec = Math.floor((ms % 60000) / 1000);
                    text = `${min} min ${sec} sec`;
                }
            }
            originalFillText.call(this, text, x, y);
        };

        canvas.dispatchEvent(new Event('resize'));
    }
});
";
        }
    }
}
