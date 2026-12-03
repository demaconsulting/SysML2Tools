## TestResults Verification

This document provides the verification evidence for the TestResults OTS software item.
Requirements for this OTS item are defined in the TestResults OTS Software Requirements document.

### Required Functionality

TestResults (`SysML2Tools-OTS-TestResults-Trx` and `SysML2Tools-OTS-TestResults-JUnit`) shall serialize
the self-validation results of the tool to TRX and JUnit XML files.

### Verification Approach

TestResults is a runtime library with no self-validation mode, so it is verified by integration test
evidence from the tests of the tool, which run the self-validation with the real package and read back the
written results file.

### Test Scenarios

**TRX results**: Self-validation with a `.trx` results file writes a TRX file. This scenario is tested by
`Validation_Run_WithTrxResultsFile_WritesTrxFile`.

**JUnit results**: Self-validation with a `.xml` results file writes a JUnit XML file. This scenario is
tested by `Validation_Run_WithXmlResultsFile_WritesXmlFile`.
