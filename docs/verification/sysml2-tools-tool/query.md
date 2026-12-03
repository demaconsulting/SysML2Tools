## DemaConsulting.SysML2Tools.Tool — Query Subsystem Verification

### Verification Approach

The Tool Query subsystem is verified using unit/integration tests in
`test/DemaConsulting.SysML2Tools.Tool.Tests/Query/QuerySubsystemTests.cs`,
`QueryVerbsTests.cs`, and `QueryErrorPathTests.cs`, plus query-specific parsing tests in
`test/DemaConsulting.SysML2Tools.Tool.Tests/Cli/ContextTests.cs` and shared resx-parity tests
in `test/DemaConsulting.SysML2Tools.Tool.Tests/Resources/ResxResourceTests.cs`. These tests
invoke `Context.Create`, `QueryCommand.RunAsync`, and `Program.RunAsync`, asserting on parsed
state, captured console output, exit code, and file-output behavior. Detailed verb semantics,
renderer behavior, and Core-side file-export helper behavior are verified separately in
`docs/verification/sysml2-tools-core/query.md`.

### Test Environment

- Framework: xUnit v3
- Target framework: net10.0
- Test project: `DemaConsulting.SysML2Tools.Tool.Tests`
- Dependencies: `DemaConsulting.SysML2Tools.Tool` (internal access via `InternalsVisibleTo`);
  inline temporary `.sysml` fixtures in the Query test helpers; OMG reference models only where
  explicitly used by the Core Query subsystem tests.

### Acceptance Criteria

- All 12 verb tokens parse to the matching `QueryVerb` and dispatch through `QueryCommand` to
  the shared Core Query API, producing exit code 0 for valid input.
- An unrecognized verb token produces an `ArgumentException` naming the bad token.
- `--element`/`-e` is required for every verb except `list`/`find`; omitting it for a verb that
  requires it produces an `ArgumentException`.
- `find` without `--kind`/`--name` produces an `ArgumentException`.
- `--element` accepts a name reached through a facade package's `public import` (reported under
  the owning qualified name together with the lookup name, in Markdown and JSON) for `describe`
  and `used-by`; a root-level alias name resolves; a name two public imports bring in as different
  elements is reported as ambiguous with both candidates; a name behind a private import reports the
  unchanged "not found" error.
- `--format markdown` and `--format json` both parse and render without error; an
  unrecognized `--format` value produces an `ArgumentException`.
- `--depth` and `--heading` affect Markdown output only and leave `--format json` output
  unchanged.
- `--output <file>` writes the rendered document to the named file instead of stdout, creating
  its folder when missing; a folder that cannot be created is a `failed to write output file`
  error with exit code 1.
- Help output remains localized through `QueryStrings`, including the workflow note, example
  invocations, schema hints, and the `--output` help text.
- `--include-connections` is accepted by the CLI without any Tool-side parsing (it is forwarded
  verbatim to Core's parser) and sets `QueryOptions.IncludeConnections`, and it is documented in
  both general help and `impact` verb help through `QueryStrings`.
- Error paths are covered: no input files, patterns supplied but none matching on disk, target
  element not found, invalid `--walk-depth`, invalid `--format`, and parse-error-containing
  input files that still complete best-effort.
- An unresolved reference in a loaded model is reported as a Warning through `context.WriteLine`
  by default and the exit code is 0. With `--strict-unresolved` (accepted by a Tool-side
  pre-scan, leaving Core's `QueryArgumentParser` and `QueryOptions` unchanged, and documented
  in the general help and every verb's help) the diagnostic is an Error written through
  `context.WriteError`; the query still runs and prints its result (markdown or JSON), and the
  exit code is 1.
- Detailed verb semantics, deterministic rendering rules, and Core exporter behavior are owned
  by the Core Query subsystem verification; the Tool layer proves orchestration, parsing,
  dispatch, and CLI reporting only.

### Test Scenarios

#### QuerySubsystemTests.cs

**`QuerySubsystem_AnyVerb_WithValidInput_DispatchesToRealLogic`** (theory, 12 cases): Verifies
that each verb dispatches successfully through `QueryCommand` and produces non-error output.
This is the Tool-side proof that the CLI adapter reaches the shared Core implementation.

#### QuerySubsystem_ElementRequiredVerb_MissingElement_ThrowsArgumentException

Verifies that omitting `--element` for any of the 10 element-scoped verbs throws an
`ArgumentException` mentioning `--element`.

#### QuerySubsystem_ListVerb_NoElementNoFiles_ReportsNoInputFilesError /

#### QuerySubsystem_FindVerb_NoElementNoFiles_ReportsNoInputFilesError

Verifies that `list`/`find` do not require `--element`, and that the next validation step
correctly reports the "no input files" error.

#### QuerySubsystem_FormatMarkdown_DispatchesWithoutError /

#### QuerySubsystem_FormatJson_DispatchesWithoutError

Verifies that both accepted `--format` values parse and render successfully end-to-end.

#### QuerySubsystem_FormatJson_UnaffectedByDepthOrHeading

Verifies that `--format json` output is unchanged when `--depth` and `--heading` are also
supplied, proving those flags are Markdown-only in the Tool layer as well.

#### QuerySubsystem_GlobPattern_ResolvesMultipleFiles

Verifies that a glob pattern such as `*.sysml` resolves through the shared `GlobFileCollector`
and that the resulting multi-file workspace is queried successfully.

#### QuerySubsystem_UnknownVerb_ThrowsArgumentException

Verifies that `Context.Create(["query", "bogus"])` throws an `ArgumentException` naming
`bogus`.

#### QuerySubsystem_QueryHelp_NoVerb_PrintsGeneralHelpWithoutThrowing

Verifies that `query --help` prints general help and returns exit code 0.

#### QuerySubsystem_QueryHelp_NoVerb_MentionsTypicalWorkflow

Verifies that the general-help path includes the workflow note recommending `list`/`find`
before element-scoped verbs.

#### QuerySubsystem_QueryHelp_NoVerb_MentionsIncludeConnectionsOption

Verifies that `query --help` prints the `--include-connections` line, including the
general-help-only qualifier `'impact' verb only`, so the option is discoverable from the
command's overall option list and not only from `impact` verb help.

#### QuerySubsystem_QueryVerbHelp_MentionsExampleInvocationAndSchemaHints (theory, 12 cases)

Verifies that `query <verb> --help` prints the real example invocation and shared
Markdown/JSON schema hints for every verb.

#### QuerySubsystem_QueryVerbHelp_WithVerb_PrintsVerbHelpWithoutThrowing

Verifies that `query uses --help` prints verb-specific help and returns exit code 0 without
requiring `--element`.

#### QuerySubsystem_ImpactVerbHelp_MentionsIncludeConnectionsOption

Verifies that `query impact --help` prints the `--include-connections` option line, keeping the
Tool's resx-sourced help text in lockstep with the grammar Core's parser actually accepts.

#### Dependencies_DepthAndHeadingOptions_ApplyToHeadingLikeOtherVerbs

Verifies end-to-end that the CLI passes heading-depth and heading-text options through to the
shared Markdown renderer even for the `dependencies` verb's special prose output.

#### Query_MarkdownAndJsonFormats_AgreeOnEntryContentAndOrder

Verifies through the full CLI path that Markdown and JSON output contain the same entry content
and deterministic order for the same query.

#### QuerySubsystem_OutputFlag_WritesToFileInsteadOfStdout

Verifies `--output <path>` writes the rendered document to the named file and that stdout does
not contain the query body.

#### QuerySubsystem_OutputInMissingFolder_CreatesFolderAndWritesFile

Runs `query list --output <path>` through `Program.Main` with the file two folder levels below a
folder that does not exist, and verifies exit code 0 and that the file holds the report.

#### QuerySubsystem_OutputFolderBlockedByFile_ReportsErrorAndExitsOne

Runs `query list --output <file>/sub/list.md` through `Program.Main`, where `<file>` is an
existing temporary file, and verifies exit code 1 and a single stderr line starting with
`query list: failed to write output file '<path>'`, with no `Unexpected error`.

#### QueryVerbsTests.cs

One or more `[Fact]` methods per verb use small inline fixtures and the full CLI path
(`Context.Create` + `Program.RunAsync`) to prove that each verb-specific command-line shape
reaches the Core Query API correctly. The detailed behavior of each verb itself is documented
and verified in `docs/verification/sysml2-tools-core/query.md`. Facade-name scenarios
(`Describe_FacadePublicImportName_ReportsOwningNameAndLookupName`,
`Describe_FacadePublicImportName_JsonFormat_IncludesLookupName`,
`UsedBy_FacadePublicImportName_ReportsReferencesToOwningElement`,
`Describe_RootAliasName_ReportsOwningNameAndLookupName`,
`Describe_AmbiguousFacadeName_ReportsAmbiguityWithCandidates`, and
`Describe_PrivateImportName_ReportsNotFound`) prove that `--element` resolves through the CLI.

#### QuerySelfModelTests.cs

Runs `query describe --element` over this repository's own `docs/sysml2` model, whose system,
subsystem, and unit packages are chained by `public import` facades. The model is located by
walking up from the test assembly.

**`QuerySelfModel_Describe_CoreUnitThroughFacade_ReportsOwningElement`**: `SysML2ToolsCore::DiagramRenderer`
is found and reported under its owning package with the facade name as the lookup name.

**`QuerySelfModel_Describe_ToolUnitThroughFacade_ReportsOwningElement`**: `SysML2ToolsTool::RenderCommand`
is found and reported under its owning package with the facade name as the lookup name.

**`QuerySelfModel_Describe_NonexistentNameThroughFacade_ReportsNotFound`**:
`SysML2ToolsCore::NoSuchThing` is reported as not found with exit code 1; the lookup completes
rather than running without end.

#### QueryErrorPathTests.cs

Covers: element not found (`context.WriteError` contains "not found in the workspace");
`find` without `--kind`/`--name`; unsupported `--format`; invalid `--walk-depth`; a file with
parse errors (diagnostics reported, command completes best-effort); no input files supplied;
and a file pattern that matches no file on disk.

#### ContextTests.cs

**`Context_Create_QueryCommand_WithVerbToken_SetsQueryVerb`**: Verifies that each verb token
parses to the matching `QueryVerb`.

**`Context_Create_QueryCommand_UnknownVerb_ThrowsArgumentException`**: Verifies that an
unrecognized verb token is rejected during parsing.

**`Context_Create_QueryCommand_NoVerbWithHelp_LeavesQueryNull`**: Verifies that `query --help`
leaves `Context.Query` null so the general-help path can run without a fake verb.

**`Context_Create_QueryCommand_WithElementFlag_SetsElement`** /
**`Context_Create_QueryCommand_WithShortElementFlag_SetsElement`**: Verify that `--element` and
`-e` populate `Query.Element`.

**`Context_Create_QueryCommand_WithDirectionFlag_SetsDirection`** /
**`Context_Create_QueryCommand_WithKindFlag_SetsKind`** /
**`Context_Create_QueryCommand_WithNameFlag_SetsNameFilter`** /
**`Context_Create_QueryCommand_WithIncludeStdlibFlag_SetsIncludeStdlibTrue`**: Verify parsing of
query-specific option fields.

**`Context_Create_QueryCommand_WithIncludeConnectionsFlag_SetsIncludeConnectionsTrue`**:
Verifies that `--include-connections` sets `Query.IncludeConnections`, proving the Tool CLI
forwards the flag to Core's parser without any Tool-side parsing of its own.

**`Context_Create_QueryCommand_WithFormatMarkdown_SetsQueryFormat`** /
**`Context_Create_QueryCommand_WithFormatJson_SetsQueryFormat`**: Verify that query's
`--format` is parsed independently of render's `--format`.

**`Context_Create_QueryCommand_WithWalkDepthFlag_SetsQueryWalkDepth`**: Verifies that
`--walk-depth` populates `Query.WalkDepth` without affecting the global heading depth.

**`Context_Create_QueryCommand_WithoutHeading_LeavesHeadingNull`** /
**`Context_Create_QueryCommand_WithHeadingFlag_SetsHeading`**: Verify heading-text parsing.

**`Context_Create_QueryCommand_WithFiles_SetsQueryFilesNotTopLevelFiles`**: Verifies that file
patterns supplied after the verb populate `Context.QueryFiles` rather than the top-level file
list used by other commands.

#### QuerySubsystem_LoadDiagnostic_PrintsFileLineColumnSeverityMessage (QuerySubsystemTests.cs)

Verifies that running a query over a model with an unresolved supertype reference (`part def X
:> DoesNotExist;`, written at line 2, column 19) prints the load diagnostic as the line
`<file>(2,19): warning: Unresolved reference: 'DoesNotExist'` — the exact format `lint` uses,
located at the reference text — and never as a raw `SysmlDiagnostic { ... }` record dump.
Satisfies `SysML2Tools-Tool-Query-LoadDiagnosticFormat` and
`SysML2Tools-Tool-Query-StrictUnresolved`.

#### QuerySubsystem_UnresolvedReference_ReportsWarningAndExitsZero (QuerySubsystemTests.cs)

Verifies that `query hierarchy --element P::X` over the same model prints the diagnostic as a
`warning:` line, still prints the result (containing `P::X`), writes nothing containing
"error" to the error stream, and exits with code 0. Satisfies
`SysML2Tools-Tool-Query-StrictUnresolved`.

#### QuerySubsystem_StrictUnresolved_UnresolvedReference_ReportsErrorPrintsResultAndExitsOne (QuerySubsystemTests.cs)

Verifies that `query hierarchy --element P::X --strict-unresolved` writes the diagnostic as
`<file>(2,19): error: Unresolved reference: 'DoesNotExist'` to the error stream, writes no
warning to the output, still prints the markdown result, and exits with code 1. Satisfies
`SysML2Tools-Tool-Query-StrictUnresolved`.

#### QuerySubsystem_StrictUnresolved_JsonFormat_ReportsErrorPrintsResultAndExitsOne (QuerySubsystemTests.cs)

Verifies that the same query with `--format json` still prints its JSON result and exits with
code 1 after writing the `error:` diagnostic. Satisfies
`SysML2Tools-Tool-Query-StrictUnresolved`.

#### Context_Create_QueryCommand_WithStrictUnresolved_SetsQueryStrictUnresolved (ContextTests.cs)

Verifies that `query list --strict-unresolved a.sysml` sets `Context.QueryStrictUnresolved`. The
Tool-side pre-scan consumes the flag before Core's public `QueryArgumentParser`, which is
unchanged. Satisfies `SysML2Tools-Tool-Query-StrictUnresolved`.

#### ResxResourceTests.cs

`ResxResource_EveryKey_ResolvesToNonEmptyText` and
`ResxResource_KeysAndAccessorProperties_AreInBidirectionalParity` verify that `QueryStrings`
remains a complete, culture-aware accessor over `QueryStrings.resx`, including the new
`--output` help text lines.
