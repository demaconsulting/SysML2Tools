## CanvasNet Verification

This document provides the verification evidence for the `CanvasNet` OTS software item.

### Required Functionality

DemaConsulting.CanvasNet.Tool renders the diagram blocks of the Markdown documents through its Pandoc filter.
Every Pandoc step of the build-docs job runs the filter, and FileAssert checks each generated document.

### Verification Approach

The build-docs job runs `dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx`
before the first document is compiled, exercising the built-in self-validation suite and recording the
results for ReqStream.

### Test Scenarios

#### CanvasNetTool_PandocFilter

**Scenario**: Self-validation runs the Pandoc filter on a document with a diagram block.

**Expected**: The diagram block is replaced by the rendered picture.

**Requirement coverage**: `SysML2Tools-OTS-CanvasNet-PandocFilter`.

#### CanvasNetTool_RenderMermaid

**Scenario**: Self-validation renders a Mermaid diagram.

**Expected**: The diagram is rendered.

**Requirement coverage**: `SysML2Tools-OTS-CanvasNet-PandocFilter`.

#### CanvasNetTool_RenderSvg

**Scenario**: Self-validation renders a drawing to SVG.

**Expected**: A valid SVG file is written.

**Requirement coverage**: `SysML2Tools-OTS-CanvasNet-PandocFilter`.
