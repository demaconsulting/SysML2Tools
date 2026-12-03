## DemaConsulting.SysML2Tools.Tool — Render Subsystem Verification

### Verification Approach

The Render subsystem is verified using unit tests in
`test/DemaConsulting.SysML2Tools.Tool.Tests/Render/RenderSubsystemTests.cs`.
Tests invoke `Program.RunAsync` with controlled `Context` instances and assert
on context output and exit code. File-writing scenarios use a temporary directory
(`Path.GetTempPath()`). Tests run against the tool's target framework.

### Test Environment

- Framework: xUnit v3
- Target framework: net10.0
- Test project: `DemaConsulting.SysML2Tools.Tool.Tests`
- Dependencies: `DemaConsulting.SysML2Tools.Tool` (internal access via `InternalsVisibleTo`)

### Acceptance Criteria

- No files supplied: `context.WriteError` is called with a message containing "no input files
  specified", and the method returns without loading
- One or more file patterns supplied but none resolve to any file on disk: `context.WriteError`
  is called with a message containing "no files matched", and the method returns without
  loading
- A glob pattern (e.g. `*.sysml`) resolves to every matching file in the target directory via
  the shared `GlobFileCollector` (see `docs/verification/sysml2-tools-core/io.md` for the
  underlying glob-semantics verification) and the workspace loads all of them
- Workspace loads without errors for a valid SysML model file
- An unresolved reference does not stop the render: it is reported as a Warning by default
  (exit code 0), or as an Error with `--strict-unresolved` (output still written, exit code 1);
  see the unresolved-reference criteria below
- SVG output produced for `--format svg` (or default)
- PNG output produced for `--format png`
- A diagram wider or taller than the PNG backend's 8192 px limit is written as a PNG scaled down to
  fit, a `warning:` line names the view and its original and scaled sizes, and the exit code is 0
- Output files written to `--output` directory, which is created when missing; a folder that
  cannot be created is a `render: failed to write output file` error with exit code 1
- No output files written when workspace has no views
- Informational message written when workspace has no views
- `--walk-depth 1` produces SVG output containing the ellipsis character `"…"` as the marker for
  truncated content
- Rendering without any theme option draws the diagram in the plain monochrome theme: the SVG
  output contains black (`#000000`) strokes and none of the light theme's tinted depth fill
  colors or the dark theme's colors
- Multiple views without `--view` renders every declared view, producing one output file per
  view, exit code 0
- Two views whose display names sanitize to the same output file name (declared in different
  packages) yield exit code 1, an error message naming both colliding qualified views and the
  shared file name, and no output files written
- `--view <name>` with a multi-view workspace renders exactly one file
- `--view <name>` naming a view that does not exist yields exit code 1 and an error message
  listing available view names
- Unsupported `--format` value throws `ArgumentException` when `RunAsync` executes (not at
  `Context.Create` parse time)
- `render --help` prints render-specific usage and options (not the generic top-level command
  list).
- A workspace with two views — one with an `expose <target>;` statement naming a resolvable
  target, one with a bogus `expose thisIdentifierDoesNotExistAnywhere;` statement — produces
  two output files whose content DIFFERS, and the bogus view's unresolved exposed name is
  visible as a diagnostic in the captured log output.
- Rendering the real OMG corpus fixture `11b-SafetyAndSecurityFeatureViews.sysml` with no
  `--view` filter produces exactly 5 output files (2 `view def`s plus 3 named `view` usages),
  regression-guarding the `VisitViewUsage` capability addition, with no false
  "Unresolved reference" diagnostic for its `render asTreeDiagram;`/`render asElementTable;`
  rendering-style members.
- `--view-type <kind> --view-target <name>` synthesizes and renders a dynamic view for a model
  with no `view def` declarations at all, for both a structurally-unconstrained kind (general)
  and a structurally-constrained kind (interconnection), producing exactly one output file and
  the "Synthesizing dynamic ... view" progress message.
- `--view-type <kind> --view-target <target>` where the target fails the requested kind's
  compatibility pre-check reports the specific pre-check diagnostic and exit code 1, rather than
  rendering a blank/broken diagram.
- `--view-type <kind> --view-target <unresolved-name>` reports a "was not found" diagnostic and
  exit code 1.
- `--view-type general --view-target <target> --filter <expr>` produces strictly narrower
  (smaller) rendered output than the same render without `--filter`, proving the filter
  expression genuinely reaches the synthesized view's rendering rather than being accepted and
  ignored.
- `--filter` without both `--view-type` and `--view-target` reports
  "--filter requires both --view-type and --view-target" and exit code 1.
- `--view-type` without `--view-target` (or vice versa) reports
  "--view-type and --view-target must be specified together" and exit code 1.
- `--view-type`/`--view-target` combined with `--view` or with `--auto` each report
  "cannot be combined with --view or --auto" and exit code 1.
- `render --help` documents the `--view-type`, `--view-target`, and `--filter` flags.
- A reference that does not resolve by SysML v2 name resolution (for example a private member of
  another package) is reported exactly once, by the load-time `Unresolved reference` diagnostic,
  with no duplicate layout warning.
- An unresolved reference is a Warning-severity diagnostic by default: the command renders and
  writes the output files and exits with code 0. With `--strict-unresolved` the same diagnostic
  is an Error-severity diagnostic written via `context.WriteError`: the command still renders
  and writes the output files, but exits with code 1 (as it already does for a syntax error).
- A view using a SysML2Tools extension `render` selector (`asGeneralDiagram`, …) that the model
  does not declare renders exactly as before, reports one portability Warning at the token, and
  exits 0, with or without `--strict-unresolved`.

### Test Scenarios

#### RenderSubsystem_NoFiles_ReportsError

Verifies that invoking the render command with zero file patterns results in an error message
written to the context containing the "no input files specified" diagnostic text, and no
workspace loading.

#### RenderSubsystem_PatternMatchesNoFiles_ReportsError

Verifies that invoking the render command with a file pattern that matches no file on disk
results in an error message written to the context containing "no files matched", and no
workspace loading.

#### RenderSubsystem_GlobPattern_ResolvesMultipleFiles

Regression test for the glob-expansion bug fix: verifies that a glob pattern such as
`*.sysml` (previously treated as a literal, never-matching file name, causing a "Failed to
read file" diagnostic and zero rendered views) now resolves to every matching `.sysml` file
in the target directory via the shared `GlobFileCollector`, and that the workspace loads and
renders successfully from all of them.

#### RenderSubsystem_WithFiles_LoadsWorkspace

Verifies that supplying a valid SysML model file loads without errors,
producing a non-null workspace in the context.

#### RenderSubsystem_FormatSvg_UsesSvgRenderer

Verifies that `--format svg` routes to the SVG renderer by confirming output file
extension is `.svg`.

#### RenderSubsystem_FormatPng_UsesPngRenderer

Verifies that `--format png` routes to the PNG renderer by confirming output file
extension is `.png`.

#### RenderSubsystem_FormatPng_WideDiagram_ScalesToFitAndWarns

Verifies that `--format png` on a view whose part tree is wider than 8192 px succeeds with exit
code 0, writes a PNG whose header width and height are within the limit, and prints a
`warning: Diagram 'WideView' (...) exceeds the 8192 px PNG limit; scaled to <w>×<h> px.` line whose
scaled size matches the written image.

#### RenderSubsystem_OversizeScope_ReportsEngineReducedEffortWarningAndExitsZero

Verifies that rendering a package of 60 definitions in six folders, each specializing one in the next
folder (more cross-folder connectors than the layout engine routes at full effort), succeeds with exit
code 0, writes the SVG, and prints exactly one `  warning:` line carrying the engine's "work limit"
reduced-routing-effort hint.

#### RenderSubsystem_NoOutputDir_UsesCurrentDirectory

Verifies that omitting `--output` causes files to be written to the current working
directory.

#### RenderSubsystem_OutputInMissingFolder_CreatesFolderAndWritesFiles

Runs `render --output <folder>` through `Program.Main` with an output folder two levels below a
folder that does not exist, and verifies exit code 0 and that the new folder holds the rendered
`.svg` files.

#### RenderSubsystem_OutputFolderBlockedByFile_ReportsErrorAndExitsOne

Runs `render --output <file>/sub` through `Program.Main`, where `<file>` is an existing temporary
file, and verifies exit code 1 and a single stderr line starting with
`render: failed to write output file`, with no `Unexpected error`.

#### RenderSubsystem_NoViews_ReportsNoOutput

Verifies that a model with no view declarations produces no output files and an
informational message.

#### RenderSubsystem_WithWalkDepth_LimitsNesting

Verifies that `--walk-depth 1` causes the SVG output to contain the ellipsis character `"…"`,
confirming that content hidden by the depth limit is marked with a trailing ellipsis.

#### RenderSubsystem_DefaultTheme_IsPlainMonochrome

Verifies that rendering a model with a view definition to SVG, with no theme option (none
exists), uses the plain monochrome theme by default: the SVG text contains `#000000` strokes and
contains neither the light theme's depth-tinted fill (`#EEF4FF`) nor a dark-theme color
(`#1A1A2E`). Satisfies `SysML2Tools-Tool-Render-DefaultTheme`.

#### RenderSubsystem_MultipleViews_NoViewFlag_RendersAllViews

Verifies that rendering a workspace with two views and no `--view` flag renders every
declared view: exit code 0, and exactly two `.svg` output files produced (one per view).

#### RenderSubsystem_DuplicateViewFileNames_ReportsCollisionError

Verifies that rendering a workspace containing two views with the same simple name
(`SharedView`), declared in different packages (`PkgA`, `PkgB`), with no `--view` flag: exit
code 1, an error message naming both colliding qualified views (`PkgA::SharedView`,
`PkgB::SharedView`) and the shared output file name (`SharedView.svg`), and no output directory
or files are created.

#### RenderSubsystem_UnknownViewFlag_ReportsErrorWithAvailableViews

Verifies that `--view <nonexistent-name>` yields exit code 1 and an error message listing
the available view names (`ViewAlpha` and `ViewBeta`).

#### RenderSubsystem_MultipleViews_WithViewFlag_RendersSelectedView

Verifies that `--view ViewAlpha` selects exactly one view from a two-view workspace and
produces a single `.svg` output file.

#### RenderSubsystem_UnsupportedFormat_ThrowsArgumentException

Verifies that `--format xml` (an unsupported value) does not throw when `Context.Create` parses
the arguments, but throws `ArgumentException` naming the bad value once `Program.RunAsync`
actually runs the render command — mirroring the timing of the `query` command's `--format`
validation.

#### RenderSubsystem_Help_PrintsRenderSpecificUsage

Verifies that `render --help` prints the render-specific usage line and its `--output`/
`--auto` flags, and does not print the generic top-level `"Commands:"` section — a
regression-proofing test for `Program.RunAsync`'s command-aware `--help` dispatch.

#### RenderSubsystem_ViewsWithDistinctExposeTargets_ProduceDifferingOutputsAndDiagnostic

End-to-end regression test: a workspace declares two `view` usages — one with `expose TargetA;`
(resolving to a `part def` with a nested child), one with `expose
thisIdentifierDoesNotExistAnywhere;` (an unresolvable target). Verifies that rendering both
without `--view` produces `ViewValid.svg` and `ViewBogus.svg` whose content DIFFERS (a view with
no resolved `Expose` edges renders the full workspace, while the valid view's sole `Expose` entry
scopes to that target's subtree), and that the captured `--log` output contains
`"thisIdentifierDoesNotExistAnywhere"` — the unresolved-reference diagnostic (a warning, so the
run exits with code 0) surfaced by
`ReferenceResolver` for the bogus exposed name. `render <target>;` plays no role in scoping —
only `expose` does, per the corrected semantics. Satisfies
`SysML2Tools-Tool-Render-UnresolvedReferenceSeverity`.

#### RenderSubsystem_OmgSafetyFeatureViewsCorpus_RendersAllNamedViewUsages

Regression guard for the `AstBuilder.VisitViewUsage` capability addition: loads and renders the
real OMG corpus fixture
`test/SysMLModels/OMG/validation/11-ViewAndViewpoint/11b-SafetyAndSecurityFeatureViews.sysml`
with no `--view` filter, asserting exactly 5 output files are produced — the 2 `view def`
declarations (`SafetyFeatureView`, `SafetyOrSecurityFeatureView`) plus the 3 named `view` usages
(`vehicleSafetyFeatureView`, `vehicleMandatorySafetyFeatureView`,
`vehicleMandatorySafetyFeatureViewStandalone`), not just the 2 `view def`s that were the only
renderable declarations before `VisitViewUsage` was added. Also asserts the captured `--log`
output contains no `"asTreeDiagram"`/`"asElementTable"` text, confirming those rendering-style
`render` members never surface a false unresolved-reference diagnostic.

#### ResxResource_EveryKey_ResolvesToNonEmptyText / ResxResource_KeysAndAccessorProperties_AreInBidirectionalParity (ResxResourceTests.cs)

For the `RenderStrings` resource base name/accessor pair (one of four covered by these theory
tests), every key discovered in `Render/RenderStrings.resx`'s invariant-culture resource set
resolves to non-null/non-empty text via `ResourceManager`, and every such key has a matching
`public static string` property on `RenderStrings` (and vice versa). Satisfies
`SysML2Tools-Tool-Render-LocalizableHelpText`.

#### RenderSubsystem_DynamicViewTypeAndTarget_RendersSynthesizedView

Verifies that `render --view-type general --view-target DynTest::Vehicle` against a model with
no `view def` declarations synthesizes and renders a view: exit code 0, the "Synthesizing
dynamic 'general' view" progress message written, and exactly one `.svg` output file produced.

#### RenderSubsystem_DynamicViewTypeInterconnection_RendersSynthesizedView

Verifies the same end-to-end path for a structurally-constrained kind: `--view-type
interconnection --view-target DynTest::Vehicle` (a `part def` with two nested `part` features)
synthesizes and renders successfully, confirming `DiagramTypeRouter` dispatch to the
interconnection strategy via the CLI.

#### RenderSubsystem_DynamicViewIncompatibleTarget_ReportsDiagnostic

Verifies that `--view-type interconnection --view-target DynTest::Engine` (a `part def` with no
nested `part` features) reports the "no nested 'part' features" diagnostic and exit code 1,
rather than rendering nothing silently.

#### RenderSubsystem_DynamicViewUnresolvedTarget_ReportsDiagnostic

Verifies that `--view-type general --view-target DynTest::DoesNotExist` reports a "was not
found" diagnostic and exit code 1.

#### RenderSubsystem_DynamicViewWithFilter_ProducesNarrowerOutput

Verifies that adding `--filter @NoSuchMetadataType` (a metadata-existence expression matching
nothing) to an otherwise-identical dynamic-view render produces a strictly smaller `.svg` output
file than the unfiltered render — proving the filter expression is genuinely evaluated by the
underlying layout strategy, not merely accepted and ignored. Uses two fully independent temp
files/output directories so the two renders cannot interfere with each other.

#### RenderSubsystem_FilterWithoutViewTypeAndTarget_ReportsError

Verifies that `--filter @Safety` with neither `--view-type` nor `--view-target` reports
"--filter requires both --view-type and --view-target" and exit code 1.

#### RenderSubsystem_ViewTypeWithoutViewTarget_ReportsError

Verifies that `--view-type general` without `--view-target` reports "--view-type and
--view-target must be specified together" and exit code 1.

#### RenderSubsystem_DynamicViewCombinedWithView_ReportsError / RenderSubsystem_DynamicViewCombinedWithAuto_ReportsError

Verify that `--view-type`/`--view-target` combined with `--view` (respectively `--auto`) each
report "cannot be combined with --view or --auto" and exit code 1.

#### RenderSubsystem_Help_DocumentsDynamicViewFlags

Verifies that `render --help` output contains `--view-type`, `--view-target`, and `--filter`.

#### RenderSubsystem_ViewExposingBarePackage_PrintsInfoHint

Verifies that rendering a view whose only expose is a bare `expose Pkg;` of a package with
members writes the view's `.svg` file, exits with code 0, and prints a
`file(line,col): info: View '...'` hint located at the view's declaration that suggests
`expose Pkg::**;`.

#### RenderSubsystem_LoadDiagnostic_PrintsFileLineColumnSeverityMessage

Verifies that rendering a model with an unresolved supertype reference (`part def X :>
DoesNotExist;`, written at line 2, column 19) prints the load diagnostic as the line
`<file>(2,19): warning: Unresolved reference: 'DoesNotExist'` — the exact format `lint` uses,
located at the reference text — and never as a raw `SysmlDiagnostic { ... }` record dump.
Satisfies `SysML2Tools-Tool-Render-LoadDiagnosticFormat`.

#### RenderSubsystem_UnresolvedReference_ReportsWarningWritesOutputAndExitsZero

Verifies that rendering a model with an unresolved supertype reference prints the `warning:`
diagnostic to the output, writes nothing containing "error" to the error stream, still writes
the view's `.svg` file, and exits with code 0. Satisfies
`SysML2Tools-Tool-Render-UnresolvedReferenceSeverity`.

#### RenderSubsystem_StrictUnresolved_UnresolvedReference_ReportsErrorWritesOutputAndExitsOne

Verifies that `render --strict-unresolved` over the same model writes the diagnostic as
`<file>(2,19): error: Unresolved reference: 'DoesNotExist'` to the error stream, still writes
the `.svg` file, and exits with code 1. Satisfies
`SysML2Tools-Tool-Render-UnresolvedReferenceSeverity`.

#### RenderSubsystem_ToolRenderSelector_RendersUnchangedWithPortabilityWarning

Verifies that rendering a view declared with `render asGeneralDiagram;` (no declaration of the
selector) writes the view's `.svg` file, prints the portability warning at the selector token
(`'asGeneralDiagram' is a SysML2Tools extension` and the suggested
`StandardViewDefinitions::GeneralView`), and exits with code 0. Satisfies
`SysML2Tools-Tool-Render-UnresolvedReferenceSeverity`.

#### RenderSubsystem_StrictUnresolved_ToolRenderSelector_RendersWithPortabilityWarning

Verifies that the same view rendered with `--strict-unresolved` still prints the portability
warning as a warning, writes nothing containing "error" to the error stream, writes the `.svg`
file, and exits with code 0. Satisfies `SysML2Tools-Tool-Render-UnresolvedReferenceSeverity`.

#### RenderSubsystem_PrivateMemberReference_ReportsOneUnresolvedDiagnosticAndNoLayoutWarning

Verifies that rendering a General view over a model in which a part is typed by a private member
of another package (`part a : P::Hidden;`) writes the view's `.svg` file, exits with code 0, and
reports the reference exactly once — the load-time `Unresolved reference: 'P::Hidden'`
diagnostic — with no layout warning mentioning a simple-name match or a failure to resolve by
SysML v2 name resolution.
