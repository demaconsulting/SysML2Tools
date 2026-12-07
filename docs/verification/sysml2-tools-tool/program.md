## Program

### Verification Approach

`Program` is verified with unit tests defined in `ProgramTests.cs`. Because `Program` directly
instantiates `Context` from real arguments and calls `Validation.Run` when needed, no mocking
is required. Tests pass controlled argument arrays and assert on captured console output and
exit codes.

### Test Environment

N/A - standard test environment.

### Acceptance Criteria

- All unit tests pass with zero failures.
- Exit code 0 is returned for all valid flag combinations.
- Exit code 1 is returned when invalid arguments are supplied to `Program.Main`.
- Expected failures (argument, file, and data errors) are printed as one `Error: {message}` line
  with no `(Parameter '...')` suffix, and exit code 1 is returned; programming faults are not
  classed as expected.
- `Program.Version` returns a non-empty, non-null string.
- The `help` command is answered before the options are parsed, and the usage information ends
  with the pointer to the help command.

### Test Scenarios

**Program_Run_WithVersionFlag_DisplaysVersionOnly**: `Program.Run` is called with a context
created from `["--version"]`; the output contains the version string, "Copyright" does not
appear, the banner prefix does not appear, and exit code is 0, confirming version-only output
with no banner. This scenario is tested by `Program_Run_WithVersionFlag_DisplaysVersionOnly`.

**Program_Run_WithHelpFlag_DisplaysUsageInformation**: `Program.Run` is called with a context
from `["--help"]`; the output contains "Usage:", "Options:", "--version", "--help", and the
`sysml2tools help [topic]` usage line, ends with the pointer to the help command, and exit code
is 0. This scenario is tested by `Program_Run_WithHelpFlag_DisplaysUsageInformation`.

**Program_Main_WithHelpVerb_PrintsHelpIndex**: `Program.Main` is invoked with `["help"]`, which is not an option; the
captured console output has the `Help topics (sysml2tools help <topic>):` header, a row for every root topic in the
index, and no banner, and the exit code is 0, confirming the help command is answered before the options are parsed.
This scenario is tested by `Program_Main_WithHelpVerb_PrintsHelpIndex`.

**Program_Run_WithValidateFlag_RunsValidation**: `Program.Run` is called with a context from
`["--validate"]`; the output contains "Total Tests:" and exit code is 0, confirming the
self-validation suite is invoked and completes successfully. This scenario is tested by
`Program_Run_WithValidateFlag_RunsValidation`.

**Program_Run_NoArguments_DisplaysDefaultBehavior**: `Program.Run` is called with an empty
argument array; the output contains the tool name and copyright notice and exit code is 0.
This scenario is tested by `Program_Run_NoArguments_DisplaysDefaultBehavior`.

**Program_Version_ReturnsNonEmptyString**: The `Program.Version` static property is read; the
returned string is non-empty and non-null, confirming the version is resolvable from the
assembly attributes. This scenario is tested by `Program_Version_ReturnsNonEmptyString`.

**Program_Main_WithInvalidArgs_ReturnsNonZeroExitCode**: `Program.Main` is invoked with
`["--invalid-argument"]`; the exit code is 1, confirming that invalid arguments are caught and
handled without re-throwing. This scenario is tested by
`Program_Main_WithInvalidArgs_ReturnsNonZeroExitCode`.

**Program_Main_WithInvalidArgs_ReportsErrorWithoutParameterName**: `Program.Main` is invoked with
`["--invalid-argument"]`; the exit code is 1 and stderr is exactly
`Error: Unsupported argument '--invalid-argument'`, with no `(Parameter 'args')` suffix. This
scenario is tested by `Program_Main_WithInvalidArgs_ReportsErrorWithoutParameterName`.

**Program_Main_WithInvalidCommandValue_ReportsErrorWithoutParameterName**: `Program.Main` is
invoked with `["query", "list", "--format", "xml", "model.sysml"]`, a value that the `query`
command rejects when it runs; the exit code is 1 and stderr is exactly the command's message
after `Error: `, with no `(Parameter 'context')` suffix. This scenario is tested by
`Program_Main_WithInvalidCommandValue_ReportsErrorWithoutParameterName`.

**Program_Main_WithUnknownQueryVerb_ReportsErrorWithoutParameterName**: `Program.Main` is invoked
with `["query", "bogus", "model.sysml"]`; the exit code is 1 and stderr starts with
`Error: Unsupported query verb 'bogus'. Valid verbs are: ` and has no `(Parameter` suffix. This
scenario is tested by `Program_Main_WithUnknownQueryVerb_ReportsErrorWithoutParameterName`.

**Program_Main_WithOptionAsLogValue_ReportsMissingValue**: `Program.Main` is invoked with
`["--log", "--silent"]`; the exit code is 1 and stderr is exactly
`Error: --log requires a filename argument`, printed despite `--silent`, confirming another option
of the tool is not taken as the log file name. This scenario is tested by
`Program_Main_WithOptionAsLogValue_ReportsMissingValue`.

**Program_Main_WithOptionAsCommandValue_ReportsMissingValue**: `Program.Main` is invoked with
`["render", "--view", "--auto", "model.sysml"]`; the exit code is 1 and stderr is exactly
`Error: --view requires a view name argument`. This scenario is tested by
`Program_Main_WithOptionAsCommandValue_ReportsMissingValue`.

**Program_Main_WithBlockedLogFolder_ReportsErrorAndReturnsOne**: A temporary file is created and
`Program.Main` is invoked with a log file below it (`<file>/sub/tool.log`), so the folder cannot be
created; the exit code is 1 and stderr is a single line starting with
`Error: Failed to open log file`, confirming a file failure takes the expected-error path. This
scenario is tested by `Program_Main_WithBlockedLogFolder_ReportsErrorAndReturnsOne`.

**Program_IsExpectedError_ExpectedFailure_ReturnsTrue**: `Program.IsExpectedError` returns true for
`ArgumentException`, `InvalidOperationException`, `IOException` and its subclasses
(`FileNotFoundException`, `DirectoryNotFoundException`, `PathTooLongException`),
`UnauthorizedAccessException`, `FormatException`, `InvalidDataException`, and `JsonException`.
Only the classification is verified here; the report and exit code are verified end to end by the
`Program_Main_*` scenarios above. This scenario is tested by
`Program_IsExpectedError_ExpectedFailure_ReturnsTrue`.

**Program_IsExpectedError_UnexpectedFailure_ReturnsFalse**: `Program.IsExpectedError` returns false
for `NullReferenceException`, `IndexOutOfRangeException`, and `NotImplementedException`, so
programming faults stay on the `Unexpected error` path. This scenario is tested by
`Program_IsExpectedError_UnexpectedFailure_ReturnsFalse`.

**Program_Run_WithShortVersionFlag_DisplaysVersion**: `Program.Run` is called with a context
from `["-v"]`; the output contains the version string and exit code is 0. This scenario is
tested by `Program_Run_WithShortVersionFlag_DisplaysVersion`.

**Program_Run_WithShortHelpFlag_DisplaysUsage**: `Program.Run` is called with a context from
`["-h"]`; the output contains "Usage:" and "Options:" and exit code is 0. This scenario is
tested by `Program_Run_WithShortHelpFlag_DisplaysUsage`.

**Program_Run_WithQuestionMarkFlag_DisplaysUsage**: `Program.Run` is called with a context from
`["-?"]`; the output contains "Usage:" and "Options:" and exit code is 0. This scenario is
tested by `Program_Run_WithQuestionMarkFlag_DisplaysUsage`.

**ResxResource_EveryKey_ResolvesToNonEmptyText / ResxResource_KeysAndAccessorProperties_AreInBidirectionalParity**
(`ResxResourceTests.cs`): For the `ProgramStrings` resource base name/accessor pair (one of
four covered by these theory tests), every key discovered in `ProgramStrings.resx`'s
invariant-culture resource set resolves to non-null/non-empty text via `ResourceManager`, and
every such key has a matching `public static string` property on `ProgramStrings` (and vice
versa) — proving `Program`'s banner/help text is genuinely resx-sourced rather than merely
duplicated alongside a dead resx file. Satisfies
`SysML2Tools-Tool-Program-LocalizableHelpText`.
