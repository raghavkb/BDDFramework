Feature: VerifyHomepageMainCards

 Validate that the DemoQA homepage loads correctly
  and displays all primary navigation cards.
@tag1
Scenario: VerifyHomepageMainCards
	Given Verify DemoQA Home Page Loads
	When User launches the DemoQA application
	Then The home page is displayed
	And All main cards should be visible
