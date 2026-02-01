## CSV Comparison Test Scenarios

### Good Scenarios
1. Matching records with same primary key
2. Records present in both files with identical values

### Negative Scenarios
4. Record present in Expected but missing in Actual
5. Record present in Actual but missing in Expected
6. Field-level mismatch for numeric values
7. Field-level mismatch for string values

### Edge Scenarios
8. CSV with headers only (no data)
9. Duplicate primary keys in CSV
10. Case sensitivity difference
11. Null / empty field values
13. Large file (simulated)
14. Partial field mismatch with multiple mismatched columns
