Tech Stack used: 
Language: C# (.NET 8)

BDD Framework: Reqnroll

Test Runner: NUnit

UI Automation: Selenium WebDriver

Reporting: Extent Reports (Spark HTML)

Build Tool: .NET CLI

Browser Support: Chrome (Headless & Normal)

Parallel Execution: NUnit + Thread-safe drivers

Project Structure
ReqnrollBDD
│
├── Configuration
│   └── TestSettings.cs          # Environment & browser configuration
│
├── Drivers
│   └── DriverFactory.cs         # Thread-safe WebDriver management
│
├── Features
│   └── *.feature                # Gherkin feature files
│
├── StepDefinitions
│   └── *.cs                     # Step implementation classes
│
├── Utilities
│   ├── Hooks.cs                 # Reqnroll hooks (Before/After)
│   └── ExtentReportManager.cs   # Centralized Extent report setup
│
├── TestResults
│   ├── Screenshots              # Step-level screenshots
│   └── *.html                   # Extent Spark HTML reports
│
├── appsettings.json             # Test configuration
└── README.md

Raghavendra K B
Senior QA / SDET Aspirant
📍 India

⭐ If you find this useful

Give the repository a ⭐ and feel free to fork or contribute!
