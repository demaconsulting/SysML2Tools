## DemaConsulting.SysML2Tools.Tool — Export Subsystem Verification

### Verification Approach

The Export subsystem is verified using unit/integration tests in two files under
`test/DemaConsulting.SysML2Tools.Tool.Tests/Export/` (`ExportSubsystemTests.cs`,
`ExportRenderingTests.cs`), plus export-specific parsing tests in
`test/DemaConsulting.SysML2Tools.Tool.Tests/Cli/ContextTests.cs` and a self-test coverage
test in `test/DemaConsulting.SysML2Tools.Tool.Tests/SelfTest/ValidationTests.cs`. Tests
invoke `Context.Create`, `ExportCommand.RunAsync`, `Program.RunAsync`, and (for the
end-to-end scenario) the built tool as a real process via `Runner.Run`, asserting on
captured console output, exit code, produced file content, and deserialized JSON/JSONL
shape. Tests run against the tool's target framework.

### Test Environment

- Framework: xUnit v3
- Target framework: net10.0
- Test project: `DemaConsulting.SysML2Tools.Tool.Tests`
- Dependencies: `DemaConsulting.SysML2Tools.Tool` (internal access via `InternalsVisibleTo`);
  OMG reference models under `test/SysMLModels/OMG/` (locatable via a repo-root search
  upward from the test assembly's output directory).

### Acceptance Criteria

- `--format json` (and the default, no `--format`) and `--format jsonl` both parse and
  dispatch without error; an unrecognized `--format` value produces an `ArgumentException`.
- `--output <file>` writes the rendered document to the named file instead of stdout, creating
  its folder when missing; a folder that cannot be created is a `failed to write output file`
  error with exit code 1.
- `--include-stdlib` toggles whether stdlib-seeded declarations/edges appear in the export;
  omitting it excludes them by default, matching `query`'s convention.
- Diagnostics are always present in the export output regardless of `--include-stdlib`.
- An unresolved reference is exported in `Diagnostics` with `Severity` Warning (1) by default,
  or Error (2) with `--strict-unresolved`; the exit code stays 0 and no load diagnostics are
  printed to the console.
- Unrecognized `-`-prefixed flags are rejected with an `ArgumentException`.
- No input files produces the "no input files" error and exit code 1; one or more patterns
  matching zero files produces the "no files matched" error and exit code 1.
- JSON output is a single indented document with a qualified-name-keyed `Declarations`
  object, an `Edges` array, and a `Diagnostics` array; declaration nodes carry their
  polymorphic `$type` discriminator and round-trip through `SysmlNode`'s own converter; an
  edge carries its optional `RawReference` only when it has one; for import and expose edges
  the text keeps the wildcard/recursive markers as written (`P`, `P::*`, `P::**`).
- JSONL output is one compact JSON object per line, each carrying a `"Kind"` discriminator
  (`"declaration"`/`"edge"`/`"diagnostic"`), with declarations, then edges, then diagnostics;
  an edge line includes `RawReference` only when the edge has one.
- A declaration node carries the additive modifier and notation members of its node type
  (`IsAbstract`, `Direction` as a string, `ValueText`, `IsReference`, `IsParallel`, `Trigger`,
  `Effect`, ...) in both JSON and JSONL output, and a model that uses none of that syntax exports
  none of those property names.
- A full CLI invocation (`export --format json`/`export --format jsonl --output <path>`)
  against a real `test/SysMLModels` fixture produces valid, deserializable JSON/JSONL
  containing non-empty declarations, edges, and diagnostics, with stdlib content correctly
  included/excluded per `--include-stdlib`.
- `export --help` prints usage/help text without throwing, including an explicit note that
  `--output` names a file (not a directory, unlike `render`'s `--output`).
- `--target <qualified-name>` restricts the exported declarations/edges to the target's
  containment subtree (expanding a usage/feature target to also include its resolved type's
  subtree); edges require both endpoints (when the source is non-null) to lie within the
  subtree.
- An unresolvable `--target` (genuinely absent, or a standard-library declaration without
  `--include-stdlib`) reports "--target '<name>' was not found in the workspace" with exit
  code 1 and no export produced; both cases share the same message.
- `--filter <expr>` narrows the exported declarations/edges using the Phase 1
  filter-expression subset, applied after `--target` scoping (or over the whole
  stdlib-filtered workspace when `--target` is absent).
- An unparsable/unsupported `--filter` expression does not abort the export: it falls back
  to the unfiltered (`--target`-scoped, if applicable) result, appending a synthetic warning
  `SysmlDiagnostic` (`FilePath = "<--filter>"`) to the output and printing a matching console
  warning, with exit code 0.
- `--target` and `--filter` compose in order — `--target` scopes first, `--filter` narrows
  the already-scoped set second — never the reverse.
- The `SysML2Tools_ExportSelfTest` self-test (part of `--validate`) passes.
- Existing `lint`/`render`/`query` test suites continue to pass unmodified, confirming no
  regression.

### Test Scenarios

#### ExportSubsystemTests.cs

**`ExportArgumentParser_NoFlags_ProducesDefaults`**: Verifies that parsing with only file
globs produces `Format = null`, `Output = null`, `IncludeStdlib = false`.

**`ExportArgumentParser_FormatFlag_CapturesRawValue`**: Verifies `--format jsonl` populates
`Format`.

**`ExportArgumentParser_OutputFlag_CapturesValue`**: Verifies `--output out.json` populates
`Output`.

**`ExportArgumentParser_IncludeStdlibFlag_SetsTrue`**: Verifies `--include-stdlib` sets
`IncludeStdlib` to `true`.

**`ExportArgumentParser_UnrecognizedFlag_ThrowsArgumentException`**: Verifies an unknown
`-`-prefixed token throws `ArgumentException`.

**`ExportArgumentParser_FormatFlagMissingValue_ThrowsArgumentException`** /
**`ExportArgumentParser_OutputFlagMissingValue_ThrowsArgumentException`**: Verifies a
trailing `--format`/`--output` with no following value throws `ArgumentException`.

**`ExportArgumentParser_TargetFlag_CapturesValue`** /
**`ExportArgumentParser_FilterFlag_CapturesValue`**: Verifies `--target <qualified-name>` /
`--filter <expr>` populate `Target`/`FilterExpression` with the raw supplied value.

**`ExportArgumentParser_TargetFlagMissingValue_ThrowsArgumentException`** /
**`ExportArgumentParser_FilterFlagMissingValue_ThrowsArgumentException`**: Verifies a
trailing `--target`/`--filter` with no following value throws `ArgumentException`.

**`ExportSubsystem_FormatJson_DispatchesAndPrintsJson`** /
**`ExportSubsystem_NoFormat_DefaultsToJson`** /
**`ExportSubsystem_FormatJsonl_DispatchesAndPrintsJsonLines`**: Verifies each accepted
`--format` value (and the default) dispatches successfully and produces output in the
expected shape.

**`ExportSubsystem_FormatJson_IncludesModifierData`**: Verifies the JSON export carries
`IsAbstract`, `Direction` (`"In"`), `ValueText`, `IsReference`, `IsParallel`, and a transition's
`Trigger`/`Effect` for a fixture that uses those constructs.

**`ExportSubsystem_FormatJsonl_DeclarationNodeIncludesModifierData`**: Verifies the JSONL
declaration line's `Node` carries the same additive members.

**`ExportSubsystem_DefaultNodes_OmitNewModifierProperties`**: Verifies a model using none of the
new syntax exports none of the new property names.

**`ExportSubsystem_InvalidFormat_ThrowsArgumentException`**: Verifies an unsupported
`--format` value throws `ArgumentException` naming the bad value.

**`ExportSubsystem_OutputFlag_WritesToFileInsteadOfStdout`**: Verifies `--output <path>`
writes the rendered document to the named file and that stdout does not contain the JSON
body.

**`ExportSubsystem_OutputFolderBlockedByFile_ReportsErrorAndExitsOne`**: Runs
`export --output <file>/sub/out.json` through `Program.Main`, where `<file>` is an existing
temporary file, and verifies exit code 1 and a single stderr line starting with
`export: failed to write output file '<path>'`, with no `Unexpected error`.

**`ExportSubsystem_NoIncludeStdlib_ExcludesStdlib`** /
**`ExportSubsystem_IncludeStdlib_IncludesStdlibAndIncreasesSize`**: Verifies stdlib
declarations/edges are excluded by default and included (with measurably larger output) when
`--include-stdlib` is supplied.

**`ExportSubsystem_UserPackageNamedLikeStdlibPackage_ExportsUserMembersOnly`**: Verifies a user
`package Parts { part def Wheel; }` is exported without `--include-stdlib` (stdlib filtering is by
origin, not by name) while the real standard-library `Parts::Part` is not.

**`ExportSubsystem_NoFiles_ReportsNoInputFilesError`** /
**`ExportSubsystem_NoMatchingFiles_ReportsNoFilesMatchedError`**: Verifies the two
file-resolution error paths report the expected message and exit code 1.

**`ExportSubsystem_ExportHelp_PrintsHelpWithoutThrowing`**: Verifies `export --help` prints
help text (including the `--output` file-vs-directory clarification, and the new `--target`/
`--filter` option lines) and exits with code 0.

**`ExportSubsystem_TargetFlag_RestrictsToSubtree`**: Verifies `--target` narrows the
exported declarations to the target's containment subtree, excluding unrelated declarations.

**`ExportSubsystem_TargetFlag_IncludesEdgesWithBothEndpointsInSubtree`**: Verifies that a
usage/feature `--target` value's usage-to-type expansion brings its resolved type into scope,
so the usage's own `Typing` edge (whose endpoints are both then in scope) survives, while an
edge to an unrelated declaration does not.

**`ExportSubsystem_TargetFlag_UnresolvedName_ReportsNotFoundError`**: Verifies a `--target`
value absent from the workspace reports the "not found" error with exit code 1.

**`ExportSubsystem_TargetFlag_StdlibTargetWithoutIncludeStdlib_ReportsNotFoundError`** /
**`ExportSubsystem_TargetFlag_StdlibTargetWithIncludeStdlib_Succeeds`**: Verifies a `--target`
value naming a standard-library declaration reports the same "not found" error without
`--include-stdlib`, and succeeds (scoping to that stdlib element's subtree) with it.

**`ExportSubsystem_FilterFlag_NarrowsDeclarations`**: Verifies `--filter` narrows the
exported declarations to those matching the supplied classification-test expression.

**`ExportSubsystem_FilterFlag_WithoutTarget_NarrowsWholeWorkspace`**: Verifies `--filter`
with no `--target` narrows the whole (stdlib-filtered) workspace, producing measurably
smaller output than the unfiltered baseline.

**`ExportSubsystem_TargetAndFilter_ComposeTargetFirstThenFilter`**: Verifies `--target` and
`--filter` compose in order — `--target` scopes to the subtree (including a usage's expanded
type) first, and `--filter` then narrows that already-scoped set further, so only elements
satisfying both narrowing steps survive.

**`ExportSubsystem_FilterFlag_UnsupportedConstruct_AddsDiagnosticAndWarns`**: Verifies an
unsupported Phase 1 `--filter` construct does not abort the export — it falls back to the
unfiltered result, appends a synthetic warning `SysmlDiagnostic` (`FilePath = "<--filter>"`,
`Severity = Warning`) to the output, and prints a matching console warning.

**`ExportSubsystem_UnresolvedReference_DiagnosticSeverityIsWarningExitCodeZero`**: Verifies that
exporting a model with an unresolved supertype reference (`part def X :> DoesNotExist;`) as JSON
exits with code 0 and carries the `Unresolved reference: 'DoesNotExist'` diagnostic in
`Diagnostics` with `Severity` Warning (1). Satisfies `SysML2Tools-Tool-Export-StrictUnresolved`.

**`ExportSubsystem_StrictUnresolved_DiagnosticSeverityIsError`**: Verifies that the same export
with `--strict-unresolved` carries the diagnostic with `Severity` Error (2) and still exits with
code 0. Satisfies `SysML2Tools-Tool-Export-StrictUnresolved`.

#### ExportRenderingTests.cs

**`ExportResultSerializerContext_DefinitionNode_RoundTripsTypeDiscriminator`** /
**`ExportResultSerializerContext_FeatureNode_UsesFeatureTypeDiscriminator`**: Verifies JSON
output for definition/feature declarations carries the correct `$type` discriminator and
deserializes back to an equivalent node.

**`ExportResultSerializerContext_EdgeKind_RoundTripsExactly`**: Verifies each
`SysmlEdgeKind` value serializes/deserializes to the same enum value in JSON output.

**`ExportResultSerializerContext_Diagnostic_AllFieldsPresent`**: Verifies diagnostic entries
in JSON output carry their expected fields (message, severity, location).

**`ExportResultSerializerContext_EdgeRawReference_RoundTripsAndIsOmittedWhenNull`**: Verifies a
JSON edge's optional `RawReference` round-trips and that an edge without one carries no
`RawReference` property.

**`ExportSubsystem_ImportAndExposeEdges_ShowWrittenReferenceText`**: Verifies a model with
`import P;`, `import P::*;`, `import P::**;`, and `expose P::*;` exports edges whose `RawReference`
is `P`, `P::*`, `P::**`, and `P::*` (twice: import and expose) in both the JSON and the JSONL
output.

**`ExportLineSerializerContext_EdgeLine_IncludesRawReferenceOnlyWhenPresent`**: Verifies the JSONL
edge line includes `"RawReference"` when the edge has one and omits it otherwise.

**`ExportLineSerializerContext_DeclarationLine_HasKindDiscriminatorAndIsCompact`** /
**`ExportLineSerializerContext_EdgeLine_HasKindDiscriminatorAndIsCompact`** /
**`ExportLineSerializerContext_DiagnosticLine_HasKindDiscriminatorAndIsCompact`**: Verifies
each JSONL line-wrapper type serializes with the correct `"Kind"` value and is a single
compact (non-indented, single-line) JSON object.

**`ExportIntegration_RealFixture_ProducesValidJsonAndJsonl`**: A full CLI end-to-end test
(via `Runner.Run`, mirroring `IntegrationTests.cs`'s process-invocation style) against
`test/SysMLModels/OMG/examples/VehicleExample/VehicleDefinitions.sysml`: runs
`export --format json` and asserts the captured output contains a valid, deserializable JSON
document with non-empty `Declarations`/`Edges`/`Diagnostics`; runs
`export --format jsonl --output <path>` and asserts the file contains one JSON object per
line, each parseable and carrying the expected `"Kind"` discriminator. Satisfies
`SysML2Tools-Tool-Export-StdlibFilter`, `SysML2Tools-Tool-Export-JsonEnvelope`, and
`SysML2Tools-Tool-Export-JsonlEnvelope`.

**`ExportIntegration_RealFixture_TargetAndFilter_ProducesScopedJson`**: A full CLI
end-to-end test (via `Runner.Run`) against the same `VehicleDefinitions.sysml` fixture,
supplying both `--target VehicleDefinitions::Vehicle` and a supported (always-matching)
`--filter` expression together: asserts the resulting JSON document is valid, strictly
smaller than an unscoped baseline export, contains no synthetic `--filter`-failure
diagnostic, and that every declaration key and edge endpoint lies within the `--target`
subtree. Satisfies `SysML2Tools-Tool-Export-Target` and `SysML2Tools-Tool-Export-Filter`.

**`ExportIntegration_OutputInMissingDirectory_CreatesDirectoryAndSucceeds`**: A full CLI
end-to-end test (via `Runner.Run`) that runs `export --format json --output <path>` with the file
below a temporary folder that does not exist, and asserts exit code 0 and that the file was
written. Satisfies `SysML2Tools-Tool-Export-OutputFolder`.

#### Validation_RunExportSelfTest_ValidModel_Passes (ValidationTests.cs)

Verifies that `Validation.RunExportSelfTestAsync` passes against the built-in self-test
model, reporting a passing `TestResult` named `SysML2Tools_ExportSelfTest`. Satisfies
`SysML2Tools-Tool-Export-SelfTest`.

#### ContextTests.cs

**`Context_Create_ExportCommand_SetsCommandExport`**: Verifies that
`Context.Create(["export"])` sets `Command` to `SysmlCommand.Export` with exit code 0.

**`Context_Create_ExportCommand_WithFormat_SetsFormat`**: Verifies that `--format jsonl`
populates `Export.Format`.

**`Context_Create_ExportCommand_WithOutput_SetsOutput`**: Verifies that
`--output out.json` populates `Export.Output`.

**`Context_Create_ExportCommand_WithIncludeStdlibFlag_SetsIncludeStdlibTrue`**: Verifies
that `--include-stdlib` sets `Export.IncludeStdlib` to `true`.

**`Context_Create_ExportCommand_WithTarget_SetsTarget`**: Verifies that
`--target Model::Vehicle` populates `Export.Target`.

**`Context_Create_ExportCommand_WithFilter_SetsFilterExpression`**: Verifies that
`--filter @Critical` populates `Export.FilterExpression`.

**`Context_Create_ExportCommand_WithStrictUnresolved_SetsStrictUnresolved`** /
**`Context_Create_ExportCommand_WithoutStrictUnresolved_DefaultsFalse`**: Verifies that
`--strict-unresolved` sets `Export.StrictUnresolved` to `true`, and that it is `false` when the
flag is absent. Satisfies `SysML2Tools-Tool-Export-StrictUnresolved`.

**`Context_Create_ExportCommand_WithFiles_SetsFiles`**: Verifies that a file pattern
supplied after the `export` token populates `Export.Files` with the matching glob.

**`Context_Create_ExportCommand_FormatWithoutValue_ThrowsArgumentException`** /
**`Context_Create_ExportCommand_OutputWithoutValue_ThrowsArgumentException`**: Verifies
that a trailing `--format`/`--output` with no following value throws `ArgumentException`
naming the flag, mirroring the `render`/`query` commands' equivalent dispatch-level tests.
