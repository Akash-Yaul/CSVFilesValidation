Feature: CsvComparison

Validate differences between expected and actual CSV files
Validate CSV comparison for good, bad, and edge case scenarios


Scenario: Happy path comparison with matching records
    Given I load CSV files from "Scenario1_HappyPath"
    When I compare expected and actual CSV files
    Then no differences should be found

  Scenario: Missing records in Actual file
    Given I load CSV files from "Scenario2_MissingRecord"
    When I compare expected and actual CSV files
    Then missing records should be reported

  Scenario: Extra records in Actual file
    Given I load CSV files from "Scenario3_ExtraRecord"
    When I compare expected and actual CSV files
    Then extra records should be reported

  Scenario: Field level mismatches
    Given I load CSV files from "Scenario4_FieldMismatch"
    When I compare expected and actual CSV files
    Then field mismatches should be reported

  Scenario: Duplicate primary key records
    Given I load CSV files from "Scenario5_DuplicateKey"
    When I compare expected and actual CSV files
    Then duplicate key issue should be identified

  Scenario: Empty CSV files
    Given I load CSV files from "Scenario6_EmptyFile"
    When I compare expected and actual CSV files
    Then comparison should complete without errors
