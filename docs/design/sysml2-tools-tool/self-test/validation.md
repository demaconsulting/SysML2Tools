### Validation

![Tool Self Test Structure](ToolSelfTestView.svg)

#### Purpose

`Validation` orchestrates the self-validation test suite. Its single responsibility is to run a
fixed set of internal tests that exercise the tool's own functionality, print a summary to the
provided `Context`, and optionally serialize the results to a file. It does not define the
tool's requirements; it verifies that the tool behaves correctly in the deployment environment.

#### Data Model

`Validation` holds no instance state. The class is `internal static`; all state is local to
`Run` and the private test methods.

**MinimumValueWidth**: `int` constant (50) — the minimum width of the value column of the
information table.

**SelfTestModel**: `string` constant — minimal SysML model containing a `view def GeneralView {}`,
`part def SensorUnit;`, and `part def ActuatorUnit;` inside `package ValidateTest`. Used by
lint and render self-tests without requiring external files.

#### Key Methods

**Run**: Entry point for the self-validation suite.

- *Parameters*: `Context context` — the output channel and results configuration.
- *Returns*: `void`.
- *Preconditions*: `context` is not null.
- *Postconditions*: A summary has been printed; if `context.ResultsFile` was set, a results
  file has been written or an error has been recorded for an unsupported extension.

Calls `PrintValidationHeader`, constructs a `TestResults` object named
`"SysML2 Tools Self-Validation"`, calls `RunVersionTest`, `RunHelpTest`,
`RunLintSelfTest`, `RunRenderSvgSelfTest`, `RunRenderPngSelfTest`,
`RunRenderDynamicViewSvgSelfTestAsync`, `RunRenderDynamicViewPngSelfTestAsync`, and
`RunRenderDynamicViewFilteredSelfTestAsync`, prints totals (using `WriteError` if any tests
failed), prints `"SysML2Tools self-test: PASSED"` or
`"SysML2Tools self-test: FAILED — N test(s) failed"`, and calls `WriteResultsFile` if
`context.ResultsFile` is set.

**PrintValidationHeader**: Writes the report heading and the information table.

- *Parameters*: `Context context` — the output channel and heading depth.
- *Returns*: `void`.

Writes a heading at `context.HeadingDepth`, then a two-column Markdown table of the tool
version, machine name, OS version, .NET runtime, and UTC time stamp. Both column widths are
computed from the rows: the name column is as wide as the longest name (or the `Information`
header), and the value column is `MinimumValueWidth` (50) characters wide, or as wide as the
longest value when one is longer. The header, the separator, and every row are padded to those
widths, so all lines of the table have the same width.

**RunVersionTest**: Verifies that `--version` produces a version string.

- *Parameters*: `Context context`, `DemaConsulting.TestResults.TestResults testResults`.
- *Returns*: `void`.

Creates a `TemporaryDirectory`, constructs a log path with `PathHelpers.SafePathCombine`,
invokes `Program.Run` with `["--silent", "--log", logFile, "--version"]`, reads the log, and
asserts the content matches a semver-like regex (`\b\d+\.\d+\.\d+`). Records pass or fail.
Any exception is caught by a broad `catch (Exception)` and recorded via `HandleTestException`.

**RunHelpTest**: Verifies that `--help` produces usage text.

- *Parameters*: `Context context`, `DemaConsulting.TestResults.TestResults testResults`.
- *Returns*: `void`.

Creates a `TemporaryDirectory`, constructs a log path with `PathHelpers.SafePathCombine`,
invokes `Program.Run` with `["--silent", "--log", logFile, "--help"]`, reads the log, and
asserts the content contains both `"Usage:"` and `"Options:"`. Records pass or fail. Any
exception is caught by a broad `catch (Exception)` and recorded via `HandleTestException`.

**RunLintSelfTestAsync**: Verifies that `SelfTestModel` produces zero lint errors.

- *Parameters*: `Context context`, `DemaConsulting.TestResults.TestResults testResults`.
- *Returns*: `Task`.

Creates a `TemporaryDirectory`, writes `SelfTestModel` to a temp file, calls
`WorkspaceLoader.LoadAsync`, and asserts `result.Diagnostics` contains no
`DiagnosticSeverity.Error` entries. Records pass or fail. Any exception is caught and
recorded via `HandleTestException`.

**RunRenderSvgSelfTestAsync**: Verifies that `SelfTestModel` renders to a non-empty SVG stream.

- *Parameters*: `Context context`, `DemaConsulting.TestResults.TestResults testResults`.
- *Returns*: `Task`.

Creates a `TemporaryDirectory`, writes `SelfTestModel` to a temp file, loads the workspace
with `WorkspaceLoader.LoadAsync`, calls `DiagramRenderer.RenderWorkspace` with
`new SvgRenderer()` and `new RenderOptions(Themes.Light)`, and asserts
`outputs.Count > 0 && outputs[0].Data.Length > 0`. Records pass or fail. Any exception is
caught and recorded via `HandleTestException`.

**RunRenderPngSelfTestAsync**: Verifies that `SelfTestModel` renders to a non-empty PNG stream.

- *Parameters*: `Context context`, `DemaConsulting.TestResults.TestResults testResults`.
- *Returns*: `Task`.

Writes `SelfTestModel` to a temp file, loads the workspace, calls `DiagramRenderer.RenderWorkspace`
with `new PngRenderer()`, and asserts non-empty output. Records pass or fail. Any exception
is caught and recorded via `HandleTestException`.

**RunRenderDynamicViewSvgSelfTestAsync**: Verifies that a dynamic (ad-hoc) view synthesized via
`DiagramRenderer.SynthesizeDynamicView` against `SelfTestModel`'s `ValidateTest` package (with
`viewType: "general"`, targeting the package itself — no `view def` involved) renders to a
non-empty SVG stream.

- *Parameters*: `Context context`, `DemaConsulting.TestResults.TestResults testResults`.
- *Returns*: `Task`.

Creates a `TemporaryDirectory`, writes `SelfTestModel` to a temp file, loads the workspace with
`WorkspaceLoader.LoadAsync`, calls `DiagramRenderer.SynthesizeDynamicView(workspace, "general",
"ValidateTest", null, out diagnostic)`, injects the synthesized node via
`workspace.AddDeclaration`, calls `DiagramRenderer.RenderWorkspace` with `new SvgRenderer()`, and
asserts `outputs.Count > 0 && outputs[0].Data.Length > 0`. Records pass or fail (including a
distinct failure message when `diagnostic` is non-null or workspace loading failed). Any
exception is caught and recorded via `HandleTestException`.

**RunRenderDynamicViewPngSelfTestAsync**: Mirrors
`RunRenderDynamicViewSvgSelfTestAsync` but with the PNG renderer.

- *Parameters*: `Context context`, `DemaConsulting.TestResults.TestResults testResults`.
- *Returns*: `Task`.

**RunRenderDynamicViewFilteredSelfTestAsync**: Verifies that a `--filter` expression matching
nothing produces a strictly smaller rendered SVG than the unfiltered equivalent, proving the
filter genuinely reaches the layout strategy.

- *Parameters*: `Context context`, `DemaConsulting.TestResults.TestResults testResults`.
- *Returns*: `Task`.

Calls a private helper (`RenderDynamicGeneralViewLengthAsync(modelFile, filterExpressionText)`)
twice, each time loading a **fresh** `WorkspaceLoader.LoadAsync` workspace (avoiding
`DiagramRenderer.SynthesizeDynamicView`'s name-collision diagnostic that a second synthesis call
against the same workspace/target would trigger) and rendering to SVG: once with
`filterExpressionText: null` and once with `filterExpressionText: "@NoSuchMetadataType"` (a
metadata-existence expression matching nothing, reusing the same expression
`GeneralViewLayoutStrategyTests` uses to produce an empty layout). Asserts the filtered length is
strictly smaller than the unfiltered length. Records pass or fail. Any exception is caught and
recorded via `HandleTestException`.

**WriteResultsFile**: Serializes `testResults` to `context.ResultsFile`.

- *Parameters*: `Context context`, `DemaConsulting.TestResults.TestResults testResults`.
- *Returns*: `void`.

Determines the format from the file extension: `.trx` uses `TrxSerializer.Serialize`; `.xml`
uses `JUnitSerializer.Serialize`. Any other extension calls `context.WriteError` with a
descriptive message and returns without writing. Before writing, it calls
`PathHelpers.CreateParentDirectory` so the folder of the results file is created when it does
not exist. Folder-creation and file-write exceptions are caught by a broad
`catch (Exception)` and reported via `context.WriteError` as
`"Error: Failed to write results file: {detail}"`.

**CreateTestResult**: Creates a `TestResult` pre-populated with class and code-base metadata.

- *Parameters*: `string testName`.
- *Returns*: `DemaConsulting.TestResults.TestResult` with `ClassName = "Validation"` and
  `CodeBase = "SysML2Tools"`.

**FinalizeTestResult**: Sets elapsed duration and appends the result to the collection.

- *Parameters*: `DemaConsulting.TestResults.TestResult test`, `DateTime startTime`,
  `DemaConsulting.TestResults.TestResults testResults`.
- *Returns*: `void`.

**HandleTestException**: Records a test failure from a caught exception.

- *Parameters*: `DemaConsulting.TestResults.TestResult test`, `Context context`,
  `string testName`, `Exception ex`.
- *Returns*: `void`.

Sets `test.Outcome` to `Failed`, records `ex.Message` as `test.ErrorMessage`, and calls
`context.WriteError` with a failure message.

**TemporaryDirectory** (nested class): Manages a temporary directory for test execution.
Implements `IDisposable`. The constructor calls `Directory.CreateDirectory` and wraps
`IOException`, `UnauthorizedAccessException`, and `ArgumentException` in
`InvalidOperationException`. `Dispose` attempts best-effort deletion of the directory tree;
`IOException` and `UnauthorizedAccessException` during cleanup are silently ignored.

#### Error Handling

`Run` throws `ArgumentNullException` if `context` is null. Each test runner wraps its body in
a broad `catch (Exception)` to ensure test-suite robustness: any unexpected exception is
recorded as a test failure via `HandleTestException` and execution continues with the next test.
`WriteResultsFile` catches file-write exceptions and reports them via `context.WriteError`.

An unsupported `context.ResultsFile` extension is treated as a user error: `WriteError` is
called with a descriptive message
(e.g., `"Error: Unsupported results file format '.json'. Use .trx or .xml extension."`) and
the method returns without writing a file, causing `context.ExitCode` to return 1.

#### Dependencies

- **Context** — output channel for header lines, test result lines, and summary totals.
- **Program** — `Program.Run` is called within each test runner to exercise the tool.
- **PathHelpers** — `SafePathCombine` constructs log file paths inside temporary directories;
  `CreateParentDirectory` creates the folder of the results file.
- **DemaConsulting.TestResults** — `TestResults`, `TestResult`, and `TestOutcome` types for
  accumulating and representing self-validation results.
- **DemaConsulting.TestResults.IO** — `TrxSerializer` and `JUnitSerializer` for serializing
  results to `.trx` and `.xml` files.

#### Callers

- **Program** — calls `Validation.Run(context)` when the `--validate` flag is set.
