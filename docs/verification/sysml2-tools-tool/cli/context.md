### Context

#### Verification Approach

`Context` is verified with unit tests defined in `ContextTests.cs`. `Context` depends on .NET
BCL types (`Console`, `StreamWriter`) and on `PathHelpers` to create the folder of the log file,
so no mocking or test doubles are required.
Tests call `Context.Create` with controlled argument arrays, inspect the resulting properties
and exit codes, and verify output written to captured streams. Tests that need a folder that
cannot be created use a path below an existing temporary file.

#### Test Environment

N/A - standard test environment.

#### Acceptance Criteria

- All unit tests pass with zero failures.
- All flag properties are correctly set for each recognized argument.
- `ArgumentException` is thrown for all unknown or malformed arguments, with no parameter-name
  suffix in its message.
- Another option name of the tool given in place of an option's value is reported as a missing
  value; any other value, including one that starts with `-`, is accepted.
- The folder of the log file is created when missing; a folder that cannot be created raises
  `InvalidOperationException`.
- `ExitCode` is 1 after `WriteError` is called and 0 otherwise.
- The boolean `--strict-unresolved` option is parsed for `lint`, `render`, `export`, and
  `query` (defaulting to false); any other spelling of an unresolved-reference option is
  rejected as an unsupported argument.
- Silent mode suppresses console output but does not affect the log file.

#### Test Scenarios

**Context_Create_NoArguments_ReturnsDefaultContext**: `Context.Create` is called with an empty
argument array; all boolean flags are false, `ResultsFile` is null, `HeadingDepth` is 1, and
exit code is 0. This scenario is tested by `Context_Create_NoArguments_ReturnsDefaultContext`.

**Context_Create_VersionFlag_SetsVersionTrue**: `Context.Create` is called with `["--version"]`;
the `Version` property is true. This scenario is tested by
`Context_Create_VersionFlag_SetsVersionTrue`.

**Context_Create_ShortVersionFlag_SetsVersionTrue**: `Context.Create` is called with `["-v"]`;
the `Version` property is true. This scenario is tested by
`Context_Create_ShortVersionFlag_SetsVersionTrue`.

**Context_Create_HelpFlag_SetsHelpTrue**: `Context.Create` is called with `["--help"]`; the
`Help` property is true. This scenario is tested by `Context_Create_HelpFlag_SetsHelpTrue`.

**Context_Create_ShortHelpFlag_H_SetsHelpTrue**: `Context.Create` is called with `["-h"]`; the
`Help` property is true. This scenario is tested by
`Context_Create_ShortHelpFlag_H_SetsHelpTrue`.

**Context_Create_ShortHelpFlag_Question_SetsHelpTrue**: `Context.Create` is called with `["-?"]`;
the `Help` property is true. This scenario is tested by
`Context_Create_ShortHelpFlag_Question_SetsHelpTrue`.

**Context_Create_SilentFlag_SetsSilentTrue**: `Context.Create` is called with `["--silent"]`;
the `Silent` property is true. This scenario is tested by
`Context_Create_SilentFlag_SetsSilentTrue`.

**Context_Create_ValidateFlag_SetsValidateTrue**: `Context.Create` is called with
`["--validate"]`; the `Validate` property is true. This scenario is tested by
`Context_Create_ValidateFlag_SetsValidateTrue`.

**Context_Create_ResultsFlag_SetsResultsFile**: `Context.Create` is called with
`["--results", "output.trx"]`; `ResultsFile` equals `"output.trx"`. This scenario is tested by
`Context_Create_ResultsFlag_SetsResultsFile`.

**Context_Create_LogFlag_OpensLogFile**: `Context.Create` is called with
`["--log", "<tmp>.log"]` and then `WriteLine` is called with a test message; the log file is
created and contains the test message. This scenario is tested by
`Context_Create_LogFlag_OpensLogFile`.

**Context_Create_UnknownArgument_ThrowsArgumentException**: `Context.Create` is called with
`["--unknown"]`; an `ArgumentException` containing "Unsupported argument" is thrown. This
scenario is tested by `Context_Create_UnknownArgument_ThrowsArgumentException`.

**Context_Create_UnknownArgument_MessageHasNoParameterName**: `Context.Create` is called with
`["--unknown"]`; the exception message is exactly `Unsupported argument '--unknown'`, with no
`(Parameter 'args')` suffix. This scenario is tested by
`Context_Create_UnknownArgument_MessageHasNoParameterName`.

**Context_Create_CommandArgumentErrors_MessagesHaveNoParameterName**: `Context.Create` is called
with one invalid invocation of each command parser and of the shared value helpers
(`lint --auto`, `render --kind`, `export --view`, `query list --auto`, `query bogus`,
`query impact --walk-depth zero`, `--depth abc`); each throws an `ArgumentException` whose
`ParamName` is null and whose message has no `(Parameter` suffix. This scenario is tested by
`Context_Create_CommandArgumentErrors_MessagesHaveNoParameterName`.

**Context_Create_LogFlag_FollowedByOption_ThrowsArgumentException**: `Context.Create` is called
with `["--log", "--silent"]`; the message is exactly `--log requires a filename argument`, so
`--silent` is not taken as the file name. This scenario is tested by
`Context_Create_LogFlag_FollowedByOption_ThrowsArgumentException`.

**Context_Create_ResultsFlag_FollowedByOption_ThrowsArgumentException**: `Context.Create` is
called with `["--results", "--validate"]`; the message is exactly
`--results requires a results filename argument`. This scenario is tested by
`Context_Create_ResultsFlag_FollowedByOption_ThrowsArgumentException`.

**Context_Create_LogFlag_FollowedByCommandOption_ThrowsArgumentException**: `Context.Create` is
called with `["render", "--log", "--auto", "model.sysml"]`; the message is exactly
`--log requires a filename argument`, confirming command-scoped option names count too. This
scenario is tested by `Context_Create_LogFlag_FollowedByCommandOption_ThrowsArgumentException`.

**Context_Create_ResultsFlag_DashPrefixedValue_SetsResultsFile**: `Context.Create` is called with
`["--results", "-results.trx"]`; `ResultsFile` is `-results.trx` and the exit code is 0,
confirming a value that only starts with `-` is accepted. This scenario is tested by
`Context_Create_ResultsFlag_DashPrefixedValue_SetsResultsFile`.

**Context_Create_LogFlag_WithoutValue_ThrowsArgumentException**: `Context.Create` is called
with `["--log"]` (value missing); an `ArgumentException` is thrown. This scenario is tested by
`Context_Create_LogFlag_WithoutValue_ThrowsArgumentException`.

**Context_Create_ResultsFlag_WithoutValue_ThrowsArgumentException**: `Context.Create` is called
with `["--results"]` (value missing); an `ArgumentException` is thrown. This scenario is tested
by `Context_Create_ResultsFlag_WithoutValue_ThrowsArgumentException`.

**Context_Create_ResultAliasFlag_SetsResultsFile**: `Context.Create` is called with
`["--result", "output.trx"]` (legacy alias); `ResultsFile` equals `"output.trx"`, identical to
the `--results` flag behavior. This scenario is tested by
`Context_Create_ResultAliasFlag_SetsResultsFile`.

**Context_Create_ResultAliasFlag_WithoutValue_ThrowsArgumentException**: `Context.Create` is
called with `["--result"]` (value missing); an `ArgumentException` is thrown. This scenario is
tested by `Context_Create_ResultAliasFlag_WithoutValue_ThrowsArgumentException`.

**Context_Create_DepthFlag_SetsHeadingDepth**: `Context.Create` is called with
`["--depth", "3"]`; `HeadingDepth` equals 3. This scenario is tested by
`Context_Create_DepthFlag_SetsHeadingDepth`.

**Context_Create_NoDepthFlag_ReturnsDefaultHeadingDepth**: `Context.Create` is called with an
empty argument array; `HeadingDepth` equals 1 (the default; valid range is 1–6). This scenario
is tested by `Context_Create_NoDepthFlag_ReturnsDefaultHeadingDepth`.

**Context_Create_DepthFlag_WithoutValue_ThrowsArgumentException**: `Context.Create` is called
with `["--depth"]` (value missing); an `ArgumentException` is thrown. This scenario is tested
by `Context_Create_DepthFlag_WithoutValue_ThrowsArgumentException`.

**Context_Create_DepthFlag_NonIntegerValue_ThrowsArgumentException**: `Context.Create` is
called with `["--depth", "abc"]`; an `ArgumentException` is thrown. This scenario is tested by
`Context_Create_DepthFlag_NonIntegerValue_ThrowsArgumentException`.

**Context_Create_DepthFlag_ZeroValue_ThrowsArgumentException**: `Context.Create` is called with
`["--depth", "0"]` (below the minimum of 1); an `ArgumentException` is thrown. This scenario
is tested by `Context_Create_DepthFlag_ZeroValue_ThrowsArgumentException`.

**Context_Create_DepthFlag_ExceedsMaxValue_ThrowsArgumentException**: *(replaced)*
`Context.Create` with `["--depth", "7"]` no longer throws; this scenario is superseded by
`Context_Create_DepthFlag_ExceedsMaxValue_ClampsHeadingDepth`.

**Context_Create_DepthFlag_ExceedsMaxValue_ClampsHeadingDepth**: `Context.Create` is called
with `["--depth", "7"]`; `HeadingDepth` is 6 (clamped). This scenario is tested by
`Context_Create_DepthFlag_ExceedsMaxValue_ClampsHeadingDepth`.

**Context_Create_ViewFlag_SetsViewName**: `Context.Create` is called with
`["render", "--view", "MyView"]`; `Render.ViewName` equals `"MyView"`. This scenario is tested by
`Context_Create_ViewFlag_SetsViewName`.

**Context_WriteLine_NotSilent_WritesToConsole**: A non-silent `Context` calls `WriteLine` with
a test message; the message appears on standard output. This scenario is tested by
`Context_WriteLine_NotSilent_WritesToConsole`.

**Context_WriteLine_Silent_DoesNotWriteToConsole**: A silent `Context` (created with
`["--silent"]`) calls `WriteLine`; standard output receives nothing, confirming `--silent`
suppresses normal output. This scenario is tested by
`Context_WriteLine_Silent_DoesNotWriteToConsole`.

**Context_WriteError_Silent_DoesNotWriteToConsole**: A silent `Context` calls `WriteError`;
standard error receives nothing, confirming `--silent` also suppresses error output. This
scenario is tested by `Context_WriteError_Silent_DoesNotWriteToConsole`.

**Context_WriteError_SetsErrorExitCode**: A `Context` calls `WriteError`; `ExitCode` is 1
after the call. This scenario is tested by `Context_WriteError_SetsErrorExitCode`.

**Context_WriteError_NotSilent_WritesToConsole**: A non-silent `Context` calls `WriteError`
with a test message; the message appears on standard error. This scenario is tested by
`Context_WriteError_NotSilent_WritesToConsole`.

**Context_WriteError_WritesToLogFile**: A `Context` created with
`["--silent", "--log", "<tmp>.log"]` calls `WriteError` with a test message; the message appears
in the log file, confirming errors are always written to the log regardless of `--silent`. This
scenario is tested by `Context_WriteError_WritesToLogFile`.

**Context_Create_LogFlag_InvalidPath_ThrowsInvalidOperationException**:
`Context.Create` is called with `["--log", "/invalid/\x00path.log"]`; an
`InvalidOperationException` is thrown because the log file cannot be opened. This
scenario is tested by `Context_Create_LogFlag_InvalidPath_ThrowsInvalidOperationException`.

**Context_Create_LogFlag_MissingFolder_CreatesLogFile**: `Context.Create` is called with
`["--silent", "--log", <path>]` where the log file is two folder levels below a temporary folder
that does not exist; after a `WriteLine`, the log file exists and holds the message. This
scenario is tested by `Context_Create_LogFlag_MissingFolder_CreatesLogFile`.

**Context_Create_LogFlag_FolderCannotBeCreated_ThrowsInvalidOperationException**: A temporary
file is created and `Context.Create` is called with a log file below it
(`<file>/sub/output.log`); an `InvalidOperationException` whose message starts with
`Failed to open log file` is thrown. This scenario is tested by
`Context_Create_LogFlag_FolderCannotBeCreated_ThrowsInvalidOperationException`.

**Context_Create_QueryCommand_WithVerbToken_SetsQueryVerb**: `Context.Create` is called with
`["query", <token>, "--element", "Pkg::Foo"]` for each of the 12 recognized verb tokens;
`Command` equals `SysmlCommand.Query` and `Query.Verb` matches the token. This scenario is
tested by the `[Theory]` `Context_Create_QueryCommand_WithVerbToken_SetsQueryVerb`.

**Context_Create_QueryCommand_UnknownVerb_ThrowsArgumentException**: `Context.Create` is
called with `["query", "bogus"]`; an `ArgumentException` containing `"bogus"` is thrown.
This scenario is tested by `Context_Create_QueryCommand_UnknownVerb_ThrowsArgumentException`.

**Context_Create_QueryCommand_NoVerbWithHelp_LeavesQueryNull**: `Context.Create` is called
with `["query", "--help"]`; `Command` equals `SysmlCommand.Query`, `Help` is true, and
`Query` is null. This scenario is tested by
`Context_Create_QueryCommand_NoVerbWithHelp_LeavesQueryNull`.

**Context_Create_QueryCommand_WithElementFlag_SetsElement**: `Context.Create` is called with
`["query", "uses", "--element", "Pkg::Foo"]`; `Query.Element` equals `"Pkg::Foo"`. This
scenario is tested by `Context_Create_QueryCommand_WithElementFlag_SetsElement`.

**Context_Create_QueryCommand_WithShortElementFlag_SetsElement**: `Context.Create` is called
with `["query", "uses", "-e", "Pkg::Foo"]`; `Query.Element` equals `"Pkg::Foo"`, identical to
`--element`. This scenario is tested by
`Context_Create_QueryCommand_WithShortElementFlag_SetsElement`.

**Context_Create_QueryCommand_WithDirectionFlag_SetsDirection**: `Context.Create` is called
with `["query", "hierarchy", "--element", "Pkg::Foo", "--direction", "up"]`; `Query.Direction`
equals `"up"`. This scenario is tested by
`Context_Create_QueryCommand_WithDirectionFlag_SetsDirection`.

**Context_Create_QueryCommand_WithKindFlag_SetsKind**: `Context.Create` is called with
`["query", "list", "--kind", "part"]`; `Query.Kind` equals `"part"`. This scenario is tested
by `Context_Create_QueryCommand_WithKindFlag_SetsKind`.

**Context_Create_QueryCommand_WithNameFlag_SetsNameFilter**: `Context.Create` is called with
`["query", "find", "--name", "Engine"]`; `Query.NameFilter` equals `"Engine"`. This scenario
is tested by `Context_Create_QueryCommand_WithNameFlag_SetsNameFilter`.

**Context_Create_QueryCommand_WithIncludeStdlibFlag_SetsIncludeStdlibTrue**: `Context.Create`
is called with `["query", "list", "--include-stdlib"]`; `Query.IncludeStdlib` is true. This
scenario is tested by
`Context_Create_QueryCommand_WithIncludeStdlibFlag_SetsIncludeStdlibTrue`.

**Context_Create_QueryCommand_WithFormatMarkdown_SetsQueryFormat**: `Context.Create` is
called with `["query", "list", "--format", "markdown"]`; `Query.Format` equals `"markdown"`
and `Context.Render` is null, confirming query's `--format` is interpreted independently of
render's `--format` (they are separate typed properties, not a shared field). This scenario is
tested by `Context_Create_QueryCommand_WithFormatMarkdown_SetsQueryFormat`.

**Context_Create_QueryCommand_WithFormatJson_SetsQueryFormat**: `Context.Create` is called
with `["query", "list", "--format", "json"]`; `Query.Format` equals `"json"`. This scenario
is tested by `Context_Create_QueryCommand_WithFormatJson_SetsQueryFormat`.

**Context_Create_QueryCommand_WithWalkDepthFlag_SetsQueryWalkDepth**: `Context.Create` is called with
`["query", "impact", "--element", "Pkg::Foo", "--walk-depth", "3"]`; `Query.WalkDepth` equals 3
and `HeadingDepth` remains 1 (default), confirming `--walk-depth` and the global `--depth` are
distinct, unrelated flags. This scenario is tested by
`Context_Create_QueryCommand_WithWalkDepthFlag_SetsQueryWalkDepth`.

**Context_Create_QueryCommand_WithFiles_SetsQueryFilesNotTopLevelFiles**: `Context.Create` is
called with `["query", "list", "*.sysml"]`; `Query.Files` contains `"*.sysml"` while
`Context.Lint`/`Context.Render` remain null, confirming query's positional files are kept
separate from `lint`/`render`'s. This scenario is tested by
`Context_Create_QueryCommand_WithFiles_SetsQueryFilesNotTopLevelFiles`.

**Context_Create_QueryCommand_WithOutputFlag_SetsQueryOutput**: `Context.Create` is called
with `["query", "list", "--output", "output/path.md"]`; `Context.QueryOutput` equals
`"output/path.md"`, confirming query's `--output` is parsed into its own `Context` property
independent of `Render.OutputDirectory`. This scenario is tested by
`Context_Create_QueryCommand_WithOutputFlag_SetsQueryOutput`.

**Context_Create_QueryCommand_OutputWithoutValue_ThrowsArgumentException**: `Context.Create`
is called with `["query", "list", "--output"]` (value missing); an `ArgumentException`
containing `"--output"` is thrown. This scenario is tested by
`Context_Create_QueryCommand_OutputWithoutValue_ThrowsArgumentException`.

**Context_Create_QueryCommand_OutputFollowedByOption_ThrowsArgumentException**: `Context.Create`
is called with `["query", "list", "--output", "--include-stdlib", "model.sysml"]`; the message is
exactly `--output requires an output file path argument`. This scenario is tested by
`Context_Create_QueryCommand_OutputFollowedByOption_ThrowsArgumentException`.

**Context_Create_QueryCommand_NameFollowedByOption_ThrowsArgumentException**: `Context.Create` is
called with `["query", "find", "--name", "--kind", "part", "model.sysml"]`; Core's query parser
reports exactly `--name requires a name filter argument`. This scenario is tested by
`Context_Create_QueryCommand_NameFollowedByOption_ThrowsArgumentException`.

**Context_Create_QueryCommand_DashPrefixedValue_SetsNameFilter**: `Context.Create` is called with
`["query", "find", "--name", "-Sensor", "model.sysml"]`; `Query.NameFilter` is `-Sensor`. This
scenario is tested by `Context_Create_QueryCommand_DashPrefixedValue_SetsNameFilter`.

**Context_Create_RenderCommand_ViewFollowedByOption_ThrowsArgumentException**: `Context.Create` is
called with `["render", "--view", "--auto", "model.sysml"]`; the message is exactly
`--view requires a view name argument`. This scenario is tested by
`Context_Create_RenderCommand_ViewFollowedByOption_ThrowsArgumentException`.

**Context_Create_RenderCommand_DashPrefixedValue_SetsOutputDirectory**: `Context.Create` is called
with `["render", "--output", "-diagrams", "model.sysml"]`; `Render.OutputDirectory` is `-diagrams`.
This scenario is tested by `Context_Create_RenderCommand_DashPrefixedValue_SetsOutputDirectory`.

**Context_Create_ExportCommand_OutputFollowedByOption_ThrowsArgumentException**: `Context.Create`
is called with `["export", "--output", "--include-stdlib", "model.sysml"]`; the message is exactly
`--output requires an output file path argument`. This scenario is tested by
`Context_Create_ExportCommand_OutputFollowedByOption_ThrowsArgumentException`.

**Context_Create_LintCommand_OutOfScopeAutoFlag_ThrowsArgumentException**: `Context.Create` is
called with `["lint", "--auto", "file.sysml"]`; an `ArgumentException` is thrown naming both
`--auto` and `lint`, confirming `lint` rejects flags belonging to other commands instead of
silently ignoring them. This scenario is tested by
`Context_Create_LintCommand_OutOfScopeAutoFlag_ThrowsArgumentException`.

**Context_Create_LintCommand_OutOfScopeKindFlag_ThrowsArgumentException**: `Context.Create` is
called with `["lint", "--kind", "part", "file.sysml"]`; an `ArgumentException` is thrown naming
both `--kind` and `lint`. This scenario is tested by
`Context_Create_LintCommand_OutOfScopeKindFlag_ThrowsArgumentException`.

**Context_Create_RenderCommand_OutOfScopeKindFlag_ThrowsArgumentException**: `Context.Create`
is called with `["render", "--kind", "foo", "file.sysml"]`; an `ArgumentException` is thrown
naming both `--kind` and `render`. This scenario is tested by
`Context_Create_RenderCommand_OutOfScopeKindFlag_ThrowsArgumentException`.

**Context_Create_RenderCommand_OutOfScopeElementFlag_ThrowsArgumentException**:
`Context.Create` is called with `["render", "--element", "Pkg::Foo", "file.sysml"]`; an
`ArgumentException` is thrown naming both `--element` and `render`. This scenario is tested by
`Context_Create_RenderCommand_OutOfScopeElementFlag_ThrowsArgumentException`.

**Context_Create_QueryCommand_OutOfScopeAutoFlag_ThrowsArgumentException**: `Context.Create`
is called with `["query", "describe", "--auto", "file.sysml"]`; an `ArgumentException` is
thrown naming both `--auto` and `query`. This scenario is tested by
`Context_Create_QueryCommand_OutOfScopeAutoFlag_ThrowsArgumentException`.

**Context_Create_QueryCommand_NoVerbNoHelp_ThrowsArgumentException**: `Context.Create` is
called with `["query"]` (no verb token, no `--help`); a clear `ArgumentException` mentioning
"verb" is thrown, rather than silently leaving `Query` null. This scenario is tested by
`Context_Create_QueryCommand_NoVerbNoHelp_ThrowsArgumentException`.

**Context_Create_RenderCommand_WithUnsupportedFormatValue_DoesNotThrowAtParseTime**:
`Context.Create` is called with `["render", "--format", "xml", "file.sysml"]`; no exception is
thrown at parse time (`Render.Format` captures the raw `"xml"` value); value validation is
deferred to `RenderCommand.RunAsync`, mirroring `query`'s `--format` validation timing. This
scenario is tested by
`Context_Create_RenderCommand_WithUnsupportedFormatValue_DoesNotThrowAtParseTime`.

**Context_Create_LintCommand_WithStrictUnresolved_SetsStrictUnresolved** /
**Context_Create_LintCommand_WithoutStrictUnresolved_DefaultsFalse**: `Context.Create` is called
with `["lint", "--strict-unresolved", "a.sysml"]` and `["lint", "a.sysml"]`;
`Lint.StrictUnresolved` is true (with `Lint.Files` equal to `["a.sysml"]`) and false
respectively. These scenarios are tested by
`Context_Create_LintCommand_WithStrictUnresolved_SetsStrictUnresolved` and
`Context_Create_LintCommand_WithoutStrictUnresolved_DefaultsFalse`.

**Context_Create_RenderCommand_WithStrictUnresolved_SetsStrictUnresolved** /
**Context_Create_RenderCommand_WithoutStrictUnresolved_DefaultsFalse** /
**Context_Create_ExportCommand_WithStrictUnresolved_SetsStrictUnresolved** /
**Context_Create_ExportCommand_WithoutStrictUnresolved_DefaultsFalse**: `Context.Create` is
called with `["render", "--strict-unresolved", "a.sysml"]` / `["render", "a.sysml"]` and
`["export", "--strict-unresolved", "a.sysml"]` / `["export", "a.sysml"]`;
`Render.StrictUnresolved` / `Export.StrictUnresolved` is true when the flag is given (with the
file list holding `"a.sysml"`) and false when it is absent. These scenarios are tested by
`Context_Create_RenderCommand_WithStrictUnresolved_SetsStrictUnresolved`,
`Context_Create_RenderCommand_WithoutStrictUnresolved_DefaultsFalse`,
`Context_Create_ExportCommand_WithStrictUnresolved_SetsStrictUnresolved`, and
`Context_Create_ExportCommand_WithoutStrictUnresolved_DefaultsFalse`.

**Context_Create_QueryCommand_WithStrictUnresolved_SetsQueryStrictUnresolved** /
**Context_Create_QueryCommand_WithoutStrictUnresolved_DefaultsFalse**: `Context.Create` is
called with `["query", "list", "--strict-unresolved", "a.sysml"]` and
`["query", "list", "a.sysml"]`; `Context.QueryStrictUnresolved` is true and false respectively,
`Query` is populated by Core's unchanged parser, and `QueryFiles` equals `["a.sysml"]` for the
first. These scenarios are tested by
`Context_Create_QueryCommand_WithStrictUnresolved_SetsQueryStrictUnresolved` and
`Context_Create_QueryCommand_WithoutStrictUnresolved_DefaultsFalse`.

**Context_Create_WarnUnresolvedFlag_ThrowsArgumentException**: `Context.Create` is called for
each of `lint`, `render`, `export`, and `query` with the former opt-out spelling of the
unresolved-reference option; an `ArgumentException` naming the option is thrown
because it is no longer supported. This scenario is tested by
`Context_Create_WarnUnresolvedFlag_ThrowsArgumentException`.
