Feature: Customers Sorting By First Name
  As a Bank Manager
  I want to sort the list of customers by First Name
  So that I can easily view customers in alphabetical order

  Scenario: Sort customers by First Name
    Given I navigate to the Banking Project main page
    When I click on "Bank Manager Login" button
    And I navigate to the "Customers" tab
    And I click on the "First Name" column header to sort
    Then the customers list should be sorted by "First Name" in descending order
    When I click on the "First Name" column header to sort again
    Then the customers list should be sorted by "First Name" in ascending order