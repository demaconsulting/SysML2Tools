## TestResults

This document describes the integration and usage design for the `TestResults` OTS software item
(the `DemaConsulting.TestResults` NuGet package).

### Purpose

TestResults writes the self-validation results of the tool as TRX or JUnit XML files, the formats that
ReqStream and CI systems read as test evidence. Like the other DEMA Consulting packages that this repository
uses, it is produced by another repository and is treated as an OTS item.

### Features Used

- **`TestResults`**, **`TestResult`**, and **`TestOutcome`** — the in-memory results of a self-validation run
- **`TrxSerializer.Serialize`** — writes the results as TRX
- **`JUnitSerializer.Serialize`** — writes the results as JUnit XML

### Integration Pattern

`Validation` is the only unit that uses the package. It collects one result per self-validation test and,
when `--results` names a `.trx` or `.xml` file, serializes the results with the matching serializer and
writes the text to that file. The serializers are static and keep no state.
