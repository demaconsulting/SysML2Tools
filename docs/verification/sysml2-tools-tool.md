# DemaConsulting.SysML2Tools.Tool

## Verification Approach

System-level verification uses end-to-end integration tests that invoke the tool as a real
process via the `Runner.Run` helper in `IntegrationTests.cs`. Each test exercises the full
stack — argument parsing, dispatch, execution, and output — and validates both exit code and
combined console output. The tests treat the tool as a black box and assert only on observable
outputs; no internal implementation details are assumed.

`Runner.Run` merges stdout and stderr into a single combined output string. Per-stream assertions
(e.g., "standard error is empty") are not possible at this level; all assertions are made
against the combined output.

Detailed, per-subsystem verification for each of the tool's seven subsystems (`Cli`, `Lint`,
`Render`, `Query`, `Export`, `SelfTest`, `Utilities`) is tracked separately under
`docs/verification/sysml2-tools-tool/*.md` (`cli.md`, `lint.md`, `render.md`, `query.md`,
`export.md`, `self-test.md`, `utilities.md`), matching the subsystem list in
`docs/design/sysml2-tools-tool.md`.

## Test Environment

Integration tests run on .NET 10.0 across Windows, Linux, and macOS. All scenarios are expected
to produce identical results on all supported platforms. Temporary files and directories are
created and cleaned up within each test.

## Acceptance Criteria

- All integration tests pass with zero failures across all supported platforms.
- Exit code 0 is returned for all valid invocations.
- Exit code 2 is returned when the `help` command names an unknown topic.
- Every command example of the help cards gives the result that its card states.
- Exit code non-zero is returned for all invalid argument combinations.
- An option name of the tool given in place of an option's value is reported as a missing value.
- The folders of output files are created when missing; a folder that cannot be created is
  reported as an error with exit code 1, never as an unexpected error.
- Results files are created at the specified paths when `--results` is used with `--validate`.
- Silent mode (`--silent`) produces empty combined output.
- The `export` subcommand produces valid JSON/JSONL output for a real fixture, honors
  `--include-stdlib`, and is covered by dedicated Export-subsystem tests (see
  `docs/verification/sysml2-tools-tool/export.md`).

## Test Scenarios

**SysML2Tools_VersionFlag_Provided_OutputsVersion**: The `--version` flag is passed as
the sole argument; the tool outputs the version string and exits with code 0. This scenario is
tested by `SysML2Tools_VersionFlag_Provided_OutputsVersion`.

**SysML2Tools_HelpFlag_Provided_OutputsUsageInformation**: The `--help` flag is passed
as the sole argument; the combined output contains "Usage" and "Options" and the tool exits
with code 0. This scenario is tested by
`SysML2Tools_HelpFlag_Provided_OutputsUsageInformation`.

**SysML2Tools_ValidateFlag_Provided_RunsValidation**: The `--validate` flag is passed as
the sole argument; the combined output contains "Total Tests:" and the tool exits with code 0,
confirming the self-validation suite runs and completes successfully. This scenario is tested by
`SysML2Tools_ValidateFlag_Provided_RunsValidation`.

**SysML2Tools_ValidateWithTrxResults_Requested_GeneratesTrxFile**: The `--validate` flag
is combined with `--results <path>.trx`; a TRX file containing a `<TestRun` XML element is
created at the specified path and the tool exits with code 0. This scenario is tested by
`SysML2Tools_ValidateWithTrxResults_Requested_GeneratesTrxFile`.

**SysML2Tools_ValidateWithXmlResults_Requested_GeneratesJUnitFile**: The `--validate` flag
is combined with `--results <path>.xml`; a JUnit XML file containing a `<testsuites` XML element
is created at the specified path and the tool exits with code 0. This scenario is tested by
`SysML2Tools_ValidateWithXmlResults_Requested_GeneratesJUnitFile`.

**SysML2Tools_SilentFlag_Provided_SuppressesOutput**: The `--version` and `--silent`
flags are passed together; the combined output is empty or whitespace-only while the tool exits
with code 0, confirming silent mode suppresses all console output. This scenario is tested by
`SysML2Tools_SilentFlag_Provided_SuppressesOutput`.

**SysML2Tools_LogFlag_Provided_WritesOutputToFile**: The `--log <path>` flag is passed
pointing to a temporary file; the tool exits with code 0 and the log file is created containing
output that also appears in the combined console output. This scenario is tested by
`SysML2Tools_LogFlag_Provided_WritesOutputToFile`.

**SysML2Tools_UnknownArgument_Provided_ReturnsError**: An unrecognized argument
(`--unknown`) is passed; the tool exits with a non-zero code and the combined output contains
an error message identifying the unknown argument. This scenario is tested by
`SysML2Tools_UnknownArgument_Provided_ReturnsError`.

**SysML2Tools_OutputFiles_MissingFolder_CreatesFolders**: `--validate` is run with `--log` and
`--results` paths below temporary folders that do not exist; the tool exits with code 0, and the
log file (containing `Total Tests:`) and the TRX file (containing `<TestRun`) were written into the
new folders. This scenario is tested by `SysML2Tools_OutputFiles_MissingFolder_CreatesFolders`.

**SysML2Tools_LogFlag_FolderCannotBeCreated_ReportsError**: `--log` names a file below an existing
temporary file, so its folder cannot be created; the tool exits with code 1, the output starts with
`Error: Failed to open log file`, and no `Unexpected error` is printed. This scenario is tested by
`SysML2Tools_LogFlag_FolderCannotBeCreated_ReportsError`.

**SysML2Tools_ResultsFlag_FolderCannotBeCreated_ReportsError**: `--validate --results` names a file
below an existing temporary file; the tests run (`Total Tests:` is printed), the output contains
`Error: Failed to write results file:`, the exit code is 1, and no `Unexpected error` is printed.
This scenario is tested by `SysML2Tools_ResultsFlag_FolderCannotBeCreated_ReportsError`.

**SysML2Tools_RenderOutputFlag_FolderCannotBeCreated_ReportsError**: `render --output` names a
folder below an existing temporary file for a model with a view; the output contains
`render: failed to write output file`, the exit code is 1, and no `Unexpected error` is printed.
This scenario is tested by `SysML2Tools_RenderOutputFlag_FolderCannotBeCreated_ReportsError`.

**SysML2Tools_LogFlag_FollowedByOption_ReportsMissingValue**: The tool is run in an empty
temporary folder with `--log --silent`; it exits with code 1, the output is exactly
`Error: --log requires a filename argument`, and the folder stays empty (no file named `--silent`
is created). This scenario is tested by `SysML2Tools_LogFlag_FollowedByOption_ReportsMissingValue`.

**SysML2Tools_ValidateWithDepth_DepthThree_OutputsCorrectHeadingLevel**: The `--validate`
flag is combined with `--depth 3`; the combined output contains `###` (heading at depth 3) and
the tool exits with code 0. This scenario is tested by
`SysML2Tools_ValidateWithDepth_DepthThree_OutputsCorrectHeadingLevel`.

**SysML2Tools_NoArguments_Invoked_DisplaysBanner**: The tool is invoked with no
arguments; the combined output contains the tool name and copyright notice and the exit code is
0. This scenario is tested by `SysML2Tools_NoArguments_Invoked_DisplaysBanner`.

**SysML2Tools_ResultAlias_LegacyFlag_WritesResultsFile**: The `--validate` flag is
combined with `--result <path>.trx` (the legacy alias); a TRX file is created at the specified
path and the tool exits with code 0. This scenario is tested by
`SysML2Tools_ResultAlias_LegacyFlag_WritesResultsFile`.

**SysML2Tools_ValidateWithBadExtension_ExtensionInvalid_ReturnsNonZero**: The `--validate`
flag is combined with `--results <path>.bad` (unsupported extension); the tool exits with a
non-zero code and no file is created at the specified path. This scenario is tested by
`SysML2Tools_ValidateWithBadExtension_ExtensionInvalid_ReturnsNonZero`.

**SysML2Tools_HelpTopics_HelpVerb_ListsTopics**: The `help` command is passed as the sole argument; the combined output
has the `Help topics (sysml2tools help <topic>):` header and lists every root topic as a row of the index (the topic id,
then its description), contains no banner, and the tool exits with code 0. This scenario is tested by
`SysML2Tools_HelpTopics_HelpVerb_ListsTopics`.

**SysML2Tools_HelpTopics_UnknownTopic_ReturnsUsageError**: The arguments `help no-such-topic`
name a topic that does not exist; the tool exits with code 2 and the combined output names the
topic. This scenario is tested by `SysML2Tools_HelpTopics_UnknownTopic_ReturnsUsageError`.

**SysML2Tools_HelpExamples_AllCommandExamples_GiveStatedResults**: The catalog that the tool
ships is built, the shared sample model in `TestData/HelpExamples` is checked to be the one the
`sysml-models` card shows, and every command example of every card is run against the built tool
in a scratch folder that holds the sample model; each run gives the exit code and output fragment
that its card states, and at least one command example exists. This scenario is tested by
`SysML2Tools_HelpExamples_AllCommandExamples_GiveStatedResults`.
