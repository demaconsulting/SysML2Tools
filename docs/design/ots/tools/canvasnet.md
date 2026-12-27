## CanvasNet Tool

This document describes the integration and usage design for the `CanvasNet` tool OTS software item.

### Purpose

The CanvasNet tool (`DemaConsulting.CanvasNet.Tool`) draws the pictures of the repository at authoring time: it
renders the SVG source of the README hero image (`docs/images/hero.svg`) to the PNG image that the README shows,
and compares a fresh drawing with the committed PNG. The documents of the repository are compiled by PrintMark,
which embeds the CanvasNet drawing library itself, so the CanvasNet command-line tool is not a part of the document
pipeline.

### Features Used

- SVG picture rendering to PNG (`canvasnet render`)
- Image comparison with thresholds (`canvasnet compare`)
- Built-in self-validation suite (`--validate`)

### Integration Pattern

The CanvasNet tool is consumed as a dotnet tool restored from the tool manifest. `docs/images/render-hero.ps1` runs
`dotnet canvasnet render` to draw the hero image and `dotnet canvasnet compare` to check that the committed image is
current. The build-docs job runs `dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx`
before the first document is compiled and stores the results as OTS evidence. It then runs
`pwsh docs/images/render-hero.ps1 -Check`, which draws the image again and fails the build when the committed
`hero.png` differs.
