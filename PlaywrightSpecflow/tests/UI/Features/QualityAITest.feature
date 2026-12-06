Feature: QualityAITest

Scenario: Test Login Operation of Quality AI WebPage
    Given I navigate to the application
    And I enter login credentials
    Then Login is successful
    And Upload the BRD document