### Validation

#### Verification Approach

`Validation` is verified with unit tests defined in `ValidationTests.cs`. Tests supply a real
`Context` object (not mocked) with controlled arguments and assert on exit codes, output
content, and result files. `Program` and `PathHelpers` also execute their real implementations;
no test doubles are introduced. Temporary directories are used for result file paths to keep
tests isolated.

#### Test Environment

N/A - standard test environment.

#### Acceptance Criteria

- All unit tests pass with zero failures.
- `Validation.Run` throws `ArgumentNullException` for a null context argument.
- The validation summary output contains "Total Tests:", "Passed:", and "Failed:".
- `context.ExitCode` is 0 when all sub-tests pass.
- TRX and JUnit XML result files are created with the correct XML root elements.
- An unsupported result file extension produces no file and an error message on the context.
- Every line of the information table has the same width.
- A results file in a missing folder is written after the folder is created; a folder that cannot
  be created is reported once as `Error: Failed to write results file:` with exit code 1.

#### Test Scenarios

**Validation_Run_NullContext_ThrowsArgumentNullException**: `Validation.Run` is called with a
null context argument; an `ArgumentNullException` is thrown, confirming the null guard at the
unit boundary. This scenario is tested by
`Validation_Run_NullContext_ThrowsArgumentNullException`.

**Validation_Run_WithSilentContext_PrintsSummary**: `Validation.Run` is called with a silent
context (output captured separately); the summary contains "Total Tests:", "Passed:", and
"Failed:", confirming the summary is always produced. This scenario is tested by
`Validation_Run_WithSilentContext_PrintsSummary`.

**Validation_Run_WithSilentContext_ExitCodeIsZero**: `Validation.Run` is called with a silent
context; `context.ExitCode` is 0 after the run, confirming all sub-tests pass in the standard
environment. This scenario is tested by `Validation_Run_WithSilentContext_ExitCodeIsZero`.

**Validation_Run_InformationTable_AllRowsHaveSameWidth**: `Validation.Run` is called with a silent
context and a log file; the seven table lines in the log (header, separator, and five value rows,
including `Time Stamp`) all have the same length. This scenario is tested by
`Validation_Run_InformationTable_AllRowsHaveSameWidth`.

**Validation_Run_WithResultsFileInMissingFolder_WritesFile**: `Validation.Run` is called with a
context whose `ResultsFile` is a `.trx` path below a temporary folder that does not exist; the
folder and the file (containing `<TestRun`) are created and the exit code is 0. This scenario is
tested by `Validation_Run_WithResultsFileInMissingFolder_WritesFile`.

**Validation_Run_WithResultsFolderBlockedByFile_ReportsError**: `Validation.Run` is called with a
context whose `ResultsFile` is below an existing file (`<file>/sub/validation.trx`); the exit code is
1 and the log contains `Error: Failed to write results file:` once, with no doubled `Error:`
prefix. This scenario is tested by `Validation_Run_WithResultsFolderBlockedByFile_ReportsError`.

**Validation_Run_WithTrxResultsFile_WritesTrxFile**: `Validation.Run` is called with a context
whose `ResultsFile` points to a temporary `.trx` path; a file is created at the specified path
and it contains a `<TestRun` XML element. This scenario is tested by
`Validation_Run_WithTrxResultsFile_WritesTrxFile`.

**Validation_Run_WithXmlResultsFile_WritesXmlFile**: `Validation.Run` is called with a context
whose `ResultsFile` points to a temporary `.xml` path; a file is created at the specified path
and it contains a `<testsuites` XML element. This scenario is tested by
`Validation_Run_WithXmlResultsFile_WritesXmlFile`.

**Validation_Run_WithUnsupportedResultsFormat_DoesNotWriteFile**: `Validation.Run` is called
with a context whose `ResultsFile` has a `.json` extension (unsupported); no file is created,
no exception is thrown, and an error message indicating the unsupported format is written to
the context. This scenario is tested by
`Validation_Run_WithUnsupportedResultsFormat_DoesNotWriteFile`.

**Validation_RunLintSelfTest_ValidModel_Passes**: The full validation suite is run with a
silent context; the log output contains `"✓ SysML2Tools_LintSelfTest"`, confirming that the
built-in model passes lint without errors. This scenario is tested by
`Validation_RunLintSelfTest_ValidModel_Passes`.

**Validation_RunRenderSvgSelfTest_ValidModel_Passes**: The full validation suite is run with
a silent context; the log output contains `"✓ SysML2Tools_RenderSvgSelfTest"`, confirming
that the SVG render pipeline produces output for the built-in model. This scenario is tested
by `Validation_RunRenderSvgSelfTest_ValidModel_Passes`.

**Validation_RunRenderPngSelfTest_ValidModel_Passes**: The full validation suite is run with
a silent context; the log output contains
`"✓ SysML2Tools_RenderPngSelfTest"`. This scenario is tested by
`Validation_RunRenderPngSelfTest_ValidModel_Passes`.

**Validation_RunRenderDynamicViewSvgSelfTest_ValidModel_Passes**: The full validation suite is
run with a silent context; the log output contains
`"✓ SysML2Tools_RenderDynamicViewSvgSelfTest"`, confirming that a dynamic view synthesized via
`DiagramRenderer.SynthesizeDynamicView` (with no `view def` in the model) renders successfully.
This scenario is tested by `Validation_RunRenderDynamicViewSvgSelfTest_ValidModel_Passes`.

**Validation_RunRenderDynamicViewPngSelfTest_ValidModel_Passes**: The full validation suite is
run with a silent context; the log output contains
`"✓ SysML2Tools_RenderDynamicViewPngSelfTest"`. This scenario is tested by
`Validation_RunRenderDynamicViewPngSelfTest_ValidModel_Passes`.

**Validation_RunRenderDynamicViewFilteredSelfTest_ValidModel_Passes**: The full validation
suite is run with a silent context; the log output contains
`"✓ SysML2Tools_RenderDynamicViewFilteredSelfTest"`, confirming that a `--filter` expression
matching nothing produces a strictly smaller rendered SVG than the unfiltered equivalent. This
scenario is tested by `Validation_RunRenderDynamicViewFilteredSelfTest_ValidModel_Passes`.

**Validation_Run_AllTestsPass_PrintsPassedSummary**: The full validation suite is run with
a silent context; the log output contains `"SysML2Tools self-test: PASSED"`, confirming
the overall outcome line is present when all tests pass. This scenario is tested by
`Validation_Run_AllTestsPass_PrintsPassedSummary`.
