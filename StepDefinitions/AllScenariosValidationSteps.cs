using CSVFilesValidation.Core.Models;
using CSVFilesValidation.Core.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSVFilesValidation.Tests.StepDefinitions
{
    [Binding]
    public class AllScenariosValidationSteps
    {
        
        private readonly TestContext _testContext;
        private Dictionary<string, CsvRecord>? expectedRecords;
        private Dictionary<string, CsvRecord>? actualRecords;
        private ComparisonResult? comparisonResult;

        public AllScenariosValidationSteps(TestContext testContext)
        {
            _testContext = testContext;

        }

        private readonly List<string> primaryKey = new() { "BAII" };

        [Given(@"I load CSV files from ""(.*)""")]
        public void GivenILoadCSVFilesFrom(string scenarioFolder)
        {
            var basePath = Path.Combine("TestData", scenarioFolder);

            var reader = new CsvReader();
            expectedRecords = reader.Read(Path.Combine(basePath, "Expected.csv"), primaryKey);
            actualRecords = reader.Read(Path.Combine(basePath, "Actual.csv"), primaryKey);
        }

        [When(@"I compare expected and actual CSV files")]
        public void WhenICompareExpectedAndActualCSVFiles()
        {
            var comparer = new CsvComparer();
            comparisonResult = comparer.Compare(expectedRecords, actualRecords);
        }

        [Then(@"no differences should be found")]
        public void ThenNoDifferencesShouldBeFound()
        {
            Assert.AreEqual(0, comparisonResult.MissingInActual.Count);
            Assert.AreEqual(0, comparisonResult.ExtraInActual.Count);
            Assert.AreEqual(0, comparisonResult.FieldMismatches.Count);
        }

        [Then(@"missing records should be reported")]
        public void ThenMissingRecordsShouldBeReported()
        {
            var missingList = comparisonResult.MissingInActual; // already initialized

            int missingCount = missingList.Count;

            var missingKeys = string.Join(
                Environment.NewLine,
                missingList
            );

            Assert.IsTrue(
                missingCount > 0,
                $"Expected missing records but none were reported.\n" +
                $"Missing Count: {missingCount}\n" +
                $"Missing Keys:\n{missingKeys}"
            );

            _testContext.WriteLine($"Missing Records Count: {missingCount}");
            _testContext.WriteLine("Missing Records (Keys):");
            _testContext.WriteLine(missingKeys);
        }

        [Then(@"extra records should be reported")]
        public void ThenExtraRecordsShouldBeReported()
        {
            var extraList = comparisonResult?.ExtraInActual ?? new List<string>();

            Assert.IsTrue(extraList.Count > 0, "Expected extra records but none were reported");

            _testContext.WriteLine($"Extra Records Count: {extraList.Count}");
            _testContext.WriteLine("Extra Records (Keys):");

            foreach (var key in extraList)
            {
                _testContext.WriteLine(key);
            }

        }

        [Then(@"field mismatches should be reported")]
        public void ThenFieldMismatchesShouldBeReported()
        {
            var mismatchList = comparisonResult?.FieldMismatches ?? new List<string>();

            Assert.IsTrue(
                mismatchList.Count > 0,
                "Expected field mismatches but none were reported"
            );

            _testContext.WriteLine($"Field Mismatch Count: {mismatchList.Count}");
            _testContext.WriteLine("Field Mismatch Details:");

            foreach (var mismatch in mismatchList)
            {
                _testContext.WriteLine(mismatch);
            }
        }

        [Then(@"whitespace mismatches should be reported")]
        public void ThenWhitespaceMismatchesShouldBeReported()
        {
            Assert.IsTrue(
                comparisonResult.FieldMismatches.Any(),
                "Whitespace differences should result in mismatches"
            );
        }

        [Then(@"duplicate key issue should be identified")]
        public void ThenDuplicateKeyIssueShouldBeIdentified()
        {
            try
            {
                var reader = new CsvReader();
                reader.Read(
                    "TestData/Scenario6_DuplicateKey/Expected.csv",
                    new List<string> { "BAII" }
                );

                Assert.Fail("Expected duplicate key exception, but none was thrown");
            }
            catch (InvalidDataException ex)
            {
                _testContext.WriteLine("RESULT: Duplicate primary key detected");
                _testContext.WriteLine($"DUPLICATE KEY: {ex.Message}");

                Assert.IsTrue(
                    ex.Message.Contains("Duplicate primary key"),
                    "Duplicate key exception message not correct"
                );
            }
        }

        [Then(@"comparison should complete without errors")]
        public void ThenComparisonShouldCompleteWithoutErrors()
        {
            // Assert.IsNotNull(comparisonResult);

            // 1. Ensure comparison ran
            Assert.IsNotNull(comparisonResult, "Comparison result should not be null");

            // 2. Check if actual file has no records
            if (actualRecords == null || actualRecords.Count == 0)
            {
                _testContext.WriteLine("RESULT: Actual CSV file is EMPTY");
                _testContext.WriteLine("INFO: File contains only headers and no data records");
                _testContext.WriteLine("STATUS: Comparison completed successfully with empty actual file");
            }
            else
            {
                _testContext.WriteLine($"RESULT: Actual CSV contains {actualRecords.Count} records");
                _testContext.WriteLine("STATUS: Comparison completed successfully");
            }
        }

    }
}
