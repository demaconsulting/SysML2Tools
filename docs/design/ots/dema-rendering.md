## DemaRendering

This document describes the integration and usage design for the `DemaRendering` OTS software item
(the `DemaConsulting.Rendering.Layout`, `DemaConsulting.Rendering.Svg`, and
`DemaConsulting.Rendering.CanvasNet` NuGet packages).

### Purpose

DemaConsulting.Rendering is the SysML-agnostic diagram engine of the tool: a layout intermediate
representation (the layout tree and layout graph), layered and containment layout algorithms, notation
styling, and SVG and PNG renderers. Like the other DEMA Consulting packages that this repository uses, it is
produced by another repository and is treated as an OTS item.

### Features Used

- **Layout model** — `LayoutGraph` and the `LayoutTree` node types that the layout strategies build
- **Layered layout algorithm** — placement, containment, and orthogonal routing of the layout graph
- **Notation styling** — box outlines, compartments, badges, port glyphs, end labels, and lifeline headers
- **Renderers** — the SVG renderer and the CanvasNet PNG renderer

### Integration Pattern

The Core library references `DemaConsulting.Rendering.Layout`: the layout strategies and `LayeredPlacement`
build a layout graph, run the layered layout algorithm, and return a `LayoutTree`, and `LayoutWarnings`
attaches layout-quality warnings to it. `DiagramRenderer` hands each tree to the renderer it is given. The
Tool references `DemaConsulting.Rendering.Svg` and `DemaConsulting.Rendering.CanvasNet`, and `RenderCommand`
selects the SVG or PNG renderer from the `--format` option. The packages are pre-releases, so their exact
versions are pinned in the project files; upgrading them requires re-running the layout and rendering tests
and a review of this design.
