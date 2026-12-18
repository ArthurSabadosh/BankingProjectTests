Feature: Sort Customers by Last Name
	As a Bank Manager
	I want to sort the list of customers by their Last Name
	So that I can view customer records in alphabetical order

Scenario: Sort customers by Last Name as Bank Manager
	Given I am on the Banking Project login page
	When I log in as Bank Manager
	And I open the Customers tab
	And I sort the customers table by Last Name
	Then the customers list should be sorted by Last Name