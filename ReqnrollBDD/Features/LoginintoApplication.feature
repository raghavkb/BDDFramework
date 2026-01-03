Feature: LoginintoApplication
As a registered user 
I want to login to the automation practice store
@SheetName:TestData
Scenario: Navigate to the applications
	Given Open the application URL in the browser
	When login with 'raagas' credentials
	Then I shoukld be logged in successfully
	And Verify the Title of the application

@SheetName:TestData
Scenario: Navigate to the application
	Then Verify the Title of the application
