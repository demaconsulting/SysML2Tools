# DemaConsulting.SysML2Tools

![Core Structure](CoreView.svg)

## Architecture

The `DemaConsulting.SysML2Tools` core library provides the Layout, Rendering,
Query, and Io subsystems for SysML v2 diagram generation, model analysis, and shared file-discovery.
It depends on `DemaConsulting.SysML2Tools.Language` for parsing, semantic
analysis, and view-filter evaluation (the Filtering subsystem, which lives in Language so
`ReferenceResolver` can evaluate filtered imports), and on `DemaConsulting.SysML2Tools.Stdlib`
for the pre-compiled standard library.

The core library provides four subsystems: **Layout**, **Rendering**,
**Query**, and **Io**. The Layout subsystem maps the SysML semantic model onto the `LayoutTree`
intermediate representation — nine immutable node record types covering all SysML diagram
elements — which is provided off-the-shelf by the `DemaConsulting.Rendering` package, and
delegates geometric placement and routing to the off-the-shelf
`DemaConsulting.Rendering.Layout` layered algorithm. The Rendering subsystem consumes the
off-the-shelf rendering contracts (`IRenderer`, `Theme`, `RenderOptions`, `RenderOutput`)
from the `DemaConsulting.Rendering.Abstractions` package and retains the SysML-coupled
`ILayoutStrategy` and `DiagramRenderer` that drive the pipeline. The Query subsystem exposes
Core's public model-analysis API — `QueryEngine`, `QueryResultRenderer`,
`QueryResultExporter`, and their shared result model — over an already-loaded
`SysmlWorkspace`; see `docs/design/sysml2-tools-core/query.md`. The Io subsystem provides
`GlobFileCollector`, a shared file glob pattern resolver used by the Tool project's `lint`,
`render`, and `query` commands; it has no dependency on the SysML semantic model.

```mermaid
flowchart TD
    subgraph External
        Language["DemaConsulting.SysML2Tools.Language"]
        Stdlib["DemaConsulting.SysML2Tools.Stdlib"]
        FilterExpressionParser["FilterExpressionParser (Language)"]
        FilterExpressionEvaluator["FilterExpressionEvaluator (Language)"]
    end
    subgraph Layout
        LayoutTree
        LayoutNode
    end
    subgraph Rendering
        DiagramRenderer
        ILayoutStrategy
        IRenderer
        Theme
        RenderOptions
    end
    subgraph Query
        QueryEngine
        QueryResultRenderer
        QueryResultExporter
    end
    subgraph Io
        GlobFileCollector
    end
    Language --> FilterExpressionParser
    Language --> FilterExpressionEvaluator
    Language --> DiagramRenderer
    Language --> QueryEngine
    Stdlib --> DiagramRenderer
    QueryEngine --> QueryResultRenderer
    QueryResultRenderer --> QueryResultExporter
    DiagramRenderer --> FilterExpressionParser
    DiagramRenderer --> FilterExpressionEvaluator
    DiagramRenderer --> ILayoutStrategy
    DiagramRenderer --> IRenderer
    ILayoutStrategy --> LayoutTree
    IRenderer --> LayoutTree
```

## External Interfaces

**IRenderer**: Low-level renderer interface.

- *Type*: Interface.
- *Role*: Consumer.
- *Contract*: `string MediaType { get; }`, `string DefaultExtension { get; }`,
  `void Render(LayoutTree layout, RenderOptions options, Stream output)`.
  Implementations must be pure and stateless.

**ILayoutStrategy**: Layout computation interface.

- *Type*: Interface.
- *Role*: Provider.
- *Contract*: `LayoutTree BuildLayout(ViewContext context, RenderOptions options)`.

**LayoutTree**: Intermediate representation for one rendered diagram view.

- *Type*: Sealed record.
- *Role*: Data container.
- *Contract*: `double Width`, `double Height`, `IReadOnlyList<LayoutNode> Nodes`.
  All coordinates are absolute; origin is top-left.

**Theme**: Visual rendering configuration.

- *Type*: Sealed record.
- *Role*: Configuration.
- *Contract*: `DepthFillColors`, `StrokeColor`, `StrokeWidth`, `LineCornerRadius`,
  `FontSizeTitle`, `FontSizeBody`, `LabelPadding`, `Font`. Three built-in instances are
  provided by `Themes.Light`, `Themes.Dark`, and `Themes.Print`; the SysML-specific monochrome
  preset `SysmlThemes.Plain` (white fills, black one-pixel strokes) is used by the `render`
  command by default.

## Dependencies

- **DemaConsulting.SysML2Tools.Language** — provides `WorkspaceLoader`, `SysmlWorkspace`,
  `SysmlNode` and all subtypes used by `DiagramRenderer` for pattern-matching view declarations,
  by `QueryEngine` for public model-analysis queries, and the `FilterExpressionParser`/
  `FilterExpressionEvaluator` pair the layouts use to evaluate view filters.
- **DemaConsulting.SysML2Tools.Stdlib** — provides `StdlibProvider.GetSymbolTable()` used
  by `DiagramRenderer` to seed the semantic workspace with the pre-compiled standard library.
- **DemaConsulting.Rendering.Layout** (runtime OTS) — the layout tree and layout graph, the layered layout
  algorithm, and notation styling used by the layout strategies. See *DemaRendering*, the OTS integration design.
- **Microsoft.Extensions.FileSystemGlobbing** (runtime OTS) — the glob matcher used by `GlobFileCollector`.
  See *FileSystemGlobbing*, the OTS integration design.

## Packaging

The `DemaConsulting.SysML2Tools.Core` NuGet package is built with `GenerateDocumentationFile`
and `DemaConsulting.ApiMark.MSBuild` (`ApiMarkPackDocs=true`), so an `api/` folder of
ApiMark-generated API reference documentation for this library's own public types is bundled
into the package at pack time. `Language` and `Stdlib` are independent, separately packable
NuGet packages that bundle their own API reference documentation the same way; Core references
them via normal `<ProjectReference>`s that `dotnet pack` resolves to ordinary NuGet
`<dependency>` entries (not embedded assemblies).

## Risk Control Measures

N/A — not a safety-classified software item.

## Data Flow

### Layout and Rendering Data Flow

1. `DiagramRenderer.RenderWorkspace` receives a `SysmlWorkspace`, an `IRenderer`, and
   `RenderOptions`. For each view declared in the workspace it constructs a `ViewContext`
   containing the view name, workspace reference, and (when available) the view's resolved
   AST node.
2. `ILayoutStrategy.BuildLayout` is called with the `ViewContext` and `RenderOptions`. Before
   building its placement input, every strategy resolves the view's `expose` scope via the shared
   `ExposeScopeResolver` helper (`ResolveExposedScope`/`IsInSubjectScope`/`IsRootRelevantToScope`/
   `IsMoreSpecificCandidate`), which scopes the returned `LayoutTree`'s content and, for the
   single-root strategies, restricts root selection as well. The Layout subsystem then produces a
   fully resolved `LayoutTree` by delegating geometric placement and routing to the off-the-shelf
   `DemaConsulting.Rendering.Layout` layered algorithm (through the `LayeredPlacement` helper),
   placing every node at absolute coordinates and routing every connector as an orthogonal
   polyline. The Rendering subsystem then renders that tree.
3. `IRenderer.Render` is called with the `LayoutTree`, `RenderOptions`, and a fresh output
   `Stream`. The renderer reads each `LayoutNode` in the tree, translates it to output-format
   primitives, and writes bytes to the stream.
4. Fill colors for `LayoutBox` nodes are derived by the renderer as
   `Theme.DepthFillColors[box.Depth % theme.DepthFillColors.Count]`.
5. Corner rounding for `LayoutLine` elbows is applied by the renderer using
   `Theme.LineCornerRadius`; `0.0` produces sharp corners.
6. Each rendered stream is wrapped in a `RenderOutput` with `SuggestedFileName` derived from
   the view name and `IRenderer.DefaultExtension`.

### Filtering Data Flow

The Filtering subsystem is part of the Language library (see
`docs/design/sysml2-tools-language/filtering.md`); Core consumes it as follows.

1. `AstBuilder` captures a view's standalone `filter [<expr>];` statement as raw source text on
   `SysmlViewNode.FilterExpressionText`.
2. `GeneralViewLayoutStrategy` passes that raw text to `FilterExpressionParser.Parse`, which
   adapts the generated SysML `ownedExpression()` parse tree into the supported Phase 1
   `FilterExpression` AST.
3. When parsing succeeds, `FilterExpressionEvaluator.Evaluate` applies the AST to the already
   expose-scoped candidate definitions by reading their directly-owned `SysmlMetadataNode`
   children; when parsing fails, layout falls back to the unfiltered scope with a warning.

### Query Data Flow

1. A library caller supplies an already-loaded `SysmlWorkspace`, `QueryOptions`, and (for
   element-scoped verbs) a resolved `SysmlNode` to `QueryEngine.Execute` or a verb-specific
   method.
2. `QueryEngine` reads the semantic workspace's declarations, reverse index, resolved edges,
   and child nodes to build a uniform `QueryResult` for the requested verb.
3. `QueryResultRenderer` sorts the result's entries once and renders Markdown or JSON; the
   `dependencies` verb's Markdown path additionally shortens shared qualified-name prefixes via
   `QualifiedNameShortener`.
4. `QueryResultExporter` optionally persists the rendered output to a caller-chosen file path.

## Design Constraints

- Platform: multi-targets net8.0, net9.0, net10.0, and net11.0 on Windows, Linux, and macOS.
- SysML v2 parsing, semantic analysis, view-filter evaluation, and the standard library are
  provided by the Language and Stdlib assemblies; the Core assembly contains only Layout,
  Rendering, Query, and Io concerns.
