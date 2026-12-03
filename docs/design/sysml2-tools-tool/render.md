## DemaConsulting.SysML2Tools.Tool — Render Subsystem

![Tool Render Structure](ToolRenderView.svg)

### Overview

The Render subsystem implements the `render` CLI verb. It provides a single internal
static class, `RenderCommand`, with one entry-point method `RunAsync`. The subsystem
coordinates workspace loading, renderer selection, and file output for the Phase 4
diagram-rendering feature.

### RenderCommand

#### Purpose

`RenderCommand.RunAsync` translates the user's CLI intent — expressed as file glob
patterns, a format option, and an output directory — into rendered diagram files on
disk. It delegates workspace loading to `WorkspaceLoader`, renderer instantiation to
a simple string comparison, and rendering orchestration to `DiagramRenderer`.

#### Data Model

No instance state. All data flows through the `Context` parameter and local variables.

- Input: `Context.Render` (a `RenderCommandOptions` populated by `RenderArgumentParser`) —
  file patterns (`Files`), format (`Format`), output path (`OutputDirectory`), view filter
  (`ViewName`), auto-view flag (`AutoView`), dynamic-view kind (`ViewType`), dynamic-view target
  (`ViewTarget`), dynamic-view filter expression (`FilterExpression`), and maximum diagram
  nesting depth (`WalkDepth`, command-scoped — parsed by `RenderArgumentParser`, unrelated to
  the global `--depth` flag; see `docs/design/sysml2-tools-tool/cli/context.md`), and the
  `--strict-unresolved` flag (`StrictUnresolved`, default `false`)
- Intermediate: `SysmlLoadResult` — workspace and diagnostics from `WorkspaceLoader`
- Output: files written to `OutputDirectory` via `File.Create`

#### Key Methods

**`RunAsync(Context context)`**

Entry point for the render command. Steps:

1. Reads `context.Render` (throwing `ArgumentException` if somehow null — defensive only, since
   `Program` only reaches here when `Context.Create` has already populated it) and validates
   that `options.Files` is non-empty; calls `context.WriteError` and returns when no patterns
   are supplied.
2. Resolves `options.Files` to concrete file paths via `GlobFileCollector.Collect(options.Files,
   [".sysml", ".kerml"], Directory.GetCurrentDirectory())` (`DemaConsulting.SysML2Tools.Io`, Core
   `Io` subsystem) — the same shared resolver used by `lint`/`query`. Calls `context.WriteError`
   and returns when the pattern list resolved to zero files (e.g., every pattern matched nothing).
3. Calls `StdlibProvider.GetSymbolTable()` to obtain the pre-resolved OMG stdlib symbol table,
   then calls `WorkspaceLoader.LoadAsync(files, stdlibTable, options.StrictUnresolved)` to load the
   workspace from the
   resolved file paths, seeded with the stdlib symbol table so stdlib elements resolve without
   re-parsing them. Unresolved references are Warning diagnostics unless `--strict-unresolved` is
   given.
4. Reports all diagnostics from `loadResult.Diagnostics`, formatting each with the shared
   `DiagnosticFormatter.Format` (the same `file(line,col): severity: message` line `lint` prints,
   with no indentation) and writing errors via `context.WriteError` and other messages via
   `context.WriteLine`.
5. Calls the private helper `TryProcessDynamicView(context, options, loadResult.Workspace, ref
   effectiveViewFilter)` (where `effectiveViewFilter` is initialized from `options.ViewName`)
   before any of the existing declared-view logic below, so the dynamic-view feature is entirely
   self-contained and does not disturb the pre-existing `--view`/`--auto` branching. This helper:
   - Reports `"render: --filter requires both --view-type and --view-target."` and returns
     `false` when `--filter` is supplied but neither `--view-type` nor `--view-target` is.
   - Returns `true` immediately (no-op) when neither `--view-type` nor `--view-target` was
     supplied — the common case.
   - Reports `"render: --view-type and --view-target must be specified together."` and returns
     `false` when only one of the two is supplied.
   - Reports `"render: --view-type/--view-target cannot be combined with --view or --auto."` and
     returns `false` when `--view-type`/`--view-target` is combined with `--view` or `--auto`.
   - Otherwise calls `DiagramRenderer.SynthesizeDynamicView(workspace, options.ViewType,
     options.ViewTarget, options.FilterExpression, out diagnostic)`; on a non-null diagnostic,
     reports `"render: {diagnostic}"` and returns `false`. On success, injects the synthesized
     view via `workspace.AddDeclaration`, sets `effectiveViewFilter` to the synthesized view's
     `Name`, writes a `"  Synthesizing dynamic '{viewType}' view for '{viewTarget}'..."` progress
     message, and returns `true`.
   `RunAsync` returns immediately when this helper returns `false`.
6. Calls `DiagramRenderer.GetViewNames(workspace)` to enumerate renderable views.
7. Calls `DiagramRenderer.GetViewNames(loadResult.Workspace)` again (via the same call at step
   6) to validate `options.ViewName` when supplied: when `options.ViewName` is not null and does
   not match any declared view name, calls `context.WriteError` with a message listing the
   available view names and returns early. When `options.ViewName` is null, no validation is
   performed here — every declared view will be rendered in step 9. (When a dynamic view was
   synthesized in step 5, `options.ViewName` is still null here — mutual exclusion with `--view`
   was already enforced — so this step never re-validates the synthesized view's name; it is
   `effectiveViewFilter`, not `options.ViewName`, that narrows rendering to it.)
8. Resolves `format = options.Format ?? "svg"` and eagerly rejects any value other than
   `"svg"`/`"png"` (case-insensitive) with `ArgumentException` naming the bad value — mirroring
   the `query` command's `--format` validation style. This is validated here, in `RunAsync`, not
   inside `RenderArgumentParser`, so an invalid `--format` value (e.g., `render --format xml`)
   throws only once the command actually runs. Selects `PngRenderer` when `format` equals
   `"png"`; `SvgRenderer` otherwise.
9. Calls `DiagramRenderer.RenderWorkspace` passing
   `new RenderOptions(SysmlThemes.Plain, DepthLimit: options.WalkDepth ?? 0)` (the plain
   monochrome theme — white fills, black one-pixel strokes; no theme option exists),
   `effectiveViewFilter` as the view filter (the synthesized dynamic view's name when one was
   synthesized in step 5; `options.ViewName` unchanged otherwise), and a `diagnostics` list
   that collects one empty-view warning per view whose diagram contains nothing renderable.
10. Writes a "No views found" message and returns when `outputs` is empty.
11. Resolves the output directory (defaults to `Directory.GetCurrentDirectory()`) and, for each
    `RenderOutput`, calls `PathHelpers.CreateParentDirectory` on the file path (creating the
    output folder when it does not exist) and writes its `Data` stream to a
    file named `RenderOutput.SuggestedFileName`, followed by that output's warnings as
    `  warning: <text>` lines: the layout warnings (including the layout engine's own, such as the hint
    that a very large scope was routed with a reduced effort), and, for a PNG larger than the raster backend's
    8192 px limit, the scale-to-fit warning `DiagramRenderer` adds (see its design doc) — the render
    still succeeds with exit code 0.
12. Prints each collected view-level diagnostic (an empty-view `warning` or a lone-package
    `info` hint) via `context.WriteLine`, formatted by `DiagnosticFormatter.Format` — the same
    `file(line,col): severity: message` form the
    `lint` command uses (the location prefix is omitted for a synthesized view with no source
    file). Every view is still written, and these diagnostics do not change the exit code,
    following the tool's convention that only errors fail a run.

**`PrintHelp(Context context)`**: Prints `render`'s usage line and its nine flags (`--output`,
`--format`, `--view`, `--auto`, `--view-type`, `--view-target`, `--filter`, `--walk-depth`,
`--strict-unresolved`; the last is a two-line description sourced from
`Render_OptionStrictUnresolved1`/`Render_OptionStrictUnresolved2`, whose second line states the
exit code 1 for models that have unresolved references).
It backs `render --help`, dispatched from `Program.RunAsync`'s command-aware help block;
`help render` prints the `render` help card instead (see the HelpCommand design). Every line printed
by `PrintHelp` is sourced from `RenderStrings`, a hand-written, culture-aware `ResourceManager`
accessor over `Render/RenderStrings.resx` — see `docs/design/sysml2-tools-tool/program.md`'s
"Localization / Resource Strings" section for the rationale and the zero-code-change
future-locale story, which applies identically here.

#### Error Handling

- Missing file patterns: `context.WriteError` is called and the method returns early.
- Patterns given but none matched any files: `context.WriteError` reports
  `"render: no files matched the given pattern(s)."` and the method returns before loading a
  workspace.
- Load diagnostics: reported to the context; rendering proceeds regardless (load errors are
  reported, processing continues). Error-severity diagnostics — syntax errors and, with
  `--strict-unresolved`, unresolved references — go through `context.WriteError`, so the run still
  produces its output files but exits 1; by default unresolved references are warnings and do not
  affect the exit code. These are
  the single report of an unresolved reference: `ReferenceResolver` emits one `Unresolved
  reference: '<name>'` diagnostic per unresolved name per file, printed before rendering, and the
  layout strategies draw no relationship for such a reference and emit no layout warning for it,
  so the same reference is never reported twice. A `render` target naming a SysML2Tools extension
  selector (`asGeneralDiagram`, ...) is reported as a portability warning only, and still renders.
- Empty view (diagram contains nothing renderable): reported as a located warning via
  `context.WriteLine`; a lone exposed package drawn without contents is reported as an `info`
  hint; both are non-fatal; the output file is still written and the exit code is unchanged.
- Multiple views without `--view`: no error; every declared view is rendered (one output file
  per view), supporting bulk "render everything" exports.
- Output file name collision: when rendering all views (`--view` not specified) with more than
  one output, and two or more views' sanitized display names produce the same output file
  name, `context.WriteError` reports every colliding group (listing the colliding qualified
  view names and the shared file name) and the method returns before any file is written for
  this run, rather than silently overwriting one view's output with another's.
- Unknown `--view` name: `context.WriteError` lists available view names and returns early.
- Unsupported `--format` value: `ArgumentException` is thrown naming the bad value and the
  valid values (`svg`, `png`); propagates to `Program.Main`'s expected-exception handler.
- No view declarations: informational message; no output files written; returns normally.
- File system errors (an output folder that cannot be created because a file has its name,
  permission denied, a malformed path): the `IOException`, `UnauthorizedAccessException`,
  `NotSupportedException`, or `ArgumentException` is caught around the write loop and reported
  via `context.WriteError` as `render: failed to write output file '<path>': <message>` (exit
  code 1), and the method returns without writing further files.
- Dynamic-view flag validation (`TryProcessDynamicView`): `--filter` without
  `--view-type`/`--view-target`, `--view-type`/`--view-target` supplied alone, and
  `--view-type`/`--view-target` combined with `--view`/`--auto` are each reported via
  `context.WriteError` with a specific message, and `RunAsync` returns before loading proceeds
  any further. A `DiagramRenderer.SynthesizeDynamicView` diagnostic (unrecognized `--view-type`,
  unresolved/wrong-kind/stdlib `--view-target`, a failed per-kind compatibility pre-check, or a
  name collision) is likewise reported via `context.WriteError`, prefixed with `"render: "`, and
  `RunAsync` returns before any output is rendered.

#### Dependencies

- `StdlibProvider` (in `DemaConsulting.SysML2Tools.Stdlib`) — supplies the pre-resolved OMG
  stdlib symbol table used to seed `WorkspaceLoader.LoadAsync`
- `GlobFileCollector` (in `DemaConsulting.SysML2Tools.Io`) — resolves `options.Files` glob
  patterns to concrete file paths before loading the workspace
- `WorkspaceLoader` (in `DemaConsulting.SysML2Tools.Semantic`) — loads workspace
- `DiagramRenderer` (in `DemaConsulting.SysML2Tools.Rendering`) — renders views; also exposes
  `GetViewIdentities` used to attribute colliding output file names back to their originating
  qualified view names, and `SynthesizeDynamicView` used by `TryProcessDynamicView` to build the
  ad-hoc view node for `--view-type`/`--view-target`/`--filter`
- `SvgRenderer` (in `DemaConsulting.Rendering.Svg`) — produces SVG output
- `PngRenderer` (in `DemaConsulting.Rendering.CanvasNet`) — produces PNG output
- `SysmlThemes` (in `DemaConsulting.SysML2Tools.Rendering`) — supplies `SysmlThemes.Plain`, the
  default monochrome theme (derived from `Themes.Light` in `DemaConsulting.Rendering.Abstractions`)
- `Context`/`RenderCommandOptions`/`RenderArgumentParser` (in `DemaConsulting.SysML2Tools.Cli`
  and `DemaConsulting.SysML2Tools.Render`) — reads arguments; writes output
- `PathHelpers` (in `DemaConsulting.SysML2Tools.Utilities`) — `CreateParentDirectory` creates the
  output folder before each diagram file is written

#### Callers

- `Program.RunToolLogicAsync` — dispatches to `RenderCommand.RunAsync` when
  `context.Command == SysmlCommand.Render`

### Requirements Traceability

| Requirement ID | Satisfied by |
| --- | --- |
| SysML2Tools-Tool-Render-Patterns | Input validation at start of `RunAsync` |
| SysML2Tools-Tool-Render-NoFilesMatched | Zero-resolved-files guard after `GlobFileCollector.Collect` in `RunAsync` |
| SysML2Tools-Tool-Render-Load | `WorkspaceLoader.LoadAsync` call in `RunAsync` |
| SysML2Tools-Tool-Render-Format | Renderer selection switch in `RunAsync` |
| SysML2Tools-Tool-Render-Output | Output directory resolution in `RunAsync` |
| SysML2Tools-Tool-Render-Empty | Empty-outputs message in `RunAsync` |
| SysML2Tools-Tool-Render-DepthLimit | `DepthLimit` passed to `RenderOptions` in `RunAsync` |
| SysML2Tools-Tool-Render-DefaultTheme | `SysmlThemes.Plain` passed to `RenderOptions` in `RunAsync` |
| SysML2Tools-Tool-Render-AllViewsExport | Default render-all-views logic using `viewNames` in `RunAsync` |
| SysML2Tools-Tool-Render-UnknownViewError | Unknown `--view` name guard using `viewNames` in `RunAsync` |
| SysML2Tools-Tool-Render-ViewSelection | `viewFilter` passed to `RenderWorkspace` in `RunAsync` |
| SysML2Tools-Tool-Render-FormatValidation | Eager `--format` value guard in `RunAsync` |
| SysML2Tools-Tool-Render-FileNameCollision | Output file name collision guard in `RunAsync` |
| SysML2Tools-Tool-Render-DynamicView | `TryProcessDynamicView` helper, called from `RunAsync` |
| SysML2Tools-Tool-Render-EmptyViewWarning | Empty-view diagnostics printed in `RunAsync` |
| SysML2Tools-Tool-Render-PngScaledToFit | Output warnings printed in `RunAsync` (scaling done by `DiagramRenderer`) |
| SysML2Tools-Tool-Render-EngineWarnings | Output warnings printed in `RunAsync` (engine warnings ride on the layout) |
| SysML2Tools-Tool-Render-UnresolvedReferenceDiagnostic | Load-diagnostic reporting (step 4) in `RunAsync` |
| SysML2Tools-Tool-Render-LoadDiagnosticFormat | Load-diagnostic reporting (step 4) in `RunAsync` |
