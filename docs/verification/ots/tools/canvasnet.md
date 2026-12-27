## CanvasNet Tool Verification

This document provides the verification evidence for the `CanvasNet` OTS software item.

### Required Functionality

The CanvasNet tool renders the README hero image from its SVG source and compares images, which
`docs/images/render-hero.ps1` uses to draw the hero image and to check that the committed image is current.

### Verification Approach

The CI build-docs job (Windows) runs `dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx`
before the first document is compiled, exercising the tool's built-in self-validation suite and recording the
results for ReqStream. The job then runs `pwsh docs/images/render-hero.ps1 -Check`, which uses the render and
compare features on the real hero image: it draws `docs/images/hero.svg` again and compares it with the committed
`hero.png`, failing the build when they differ. A passing job is evidence that both features work against the
repository's own drawing.

### Test Scenarios

#### CanvasNetTool_RenderSvg

**Scenario**: Self-validation renders a drawing to SVG.

**Expected**: A well-formed SVG is written.

**Requirement coverage**: `SysML2Tools-OTS-CanvasNet-Render`.

#### CanvasNetTool_RenderPng

**Scenario**: Self-validation renders a drawing to PNG.

**Expected**: A PNG of the requested size is written.

**Requirement coverage**: `SysML2Tools-OTS-CanvasNet-Render`.

#### CanvasNetTool_Compare

**Scenario**: Self-validation compares two images against thresholds.

**Expected**: The comparison result honors the thresholds.

**Requirement coverage**: `SysML2Tools-OTS-CanvasNet-Render`.
