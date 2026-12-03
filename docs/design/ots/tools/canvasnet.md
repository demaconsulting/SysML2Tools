## CanvasNet

This document describes the integration and usage design for the `CanvasNet` OTS software item.

### Purpose

CanvasNet (`DemaConsulting.CanvasNet.Tool`) draws the diagrams of the documentation. It renders the diagram
blocks of the Markdown documents, such as Mermaid, during the Pandoc conversion, so the document build needs
no Node.js or browser.

### Features Used

- Pandoc filter (`canvasnet pandoc-filter`) that renders diagram blocks into the HTML
- Built-in self-validation suite (`--validate`)

### Integration Pattern

CanvasNet is consumed as a dotnet tool restored from the tool manifest. Every document definition lists
`docs/filters/canvasnet.lua` as a Pandoc filter, which starts `canvasnet pandoc-filter` once per document,
so each Pandoc step of the build-docs job uses it. Tool qualification evidence is produced in the build-docs
job, before the first document is compiled, by
`dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx`.
