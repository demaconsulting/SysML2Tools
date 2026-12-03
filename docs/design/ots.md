# OTS Software Integration Design

This document provides the integration and usage design for all Off-The-Shelf (OTS) software
items used by the SysML2 Tools.

## Scope

OTS items are third-party tools and libraries consumed by the project. This document covers the
integration pattern and usage design for each item. The internal design of OTS items is out of
scope; only how this project integrates and uses each item is documented.

## OTS Categories

OTS items fall into two categories:

- **Runtime OTS items** are linked into the libraries or the tool and ship with them. They are parts
  of the system that uses them in `docs/sysml2/model/ots.sysml`, and their design documents are in
  `ots/`.
- **OTS tools** build, test, document, and check the repository but never ship. They are the parts of
  the `Toolchain` in `docs/sysml2/model/tools.sysml`, and their design documents are in `ots/tools/`:

![OTS Tools](ToolchainView.svg)

The previous SysML2Tools release, which lints and renders the architecture model of this repository,
is the repository's own package rather than a third-party item, so it is a Shared Package (see
*Shared Package Integration Design*).

## Runtime OTS Items

- ANTLR4 (*antlr4.md*) — ANTLR4 runtime (Antlr4.Runtime.Standard), used by the Language library
- DemaRendering (*dema-rendering.md*) — layout and SVG/PNG rendering engine, used by the Core
  library and the tool
- FileSystemGlobbing (*file-system-globbing.md*) — glob matcher, used by the Core library
- HelpCards (*help-cards.md*) — built-in help library, used by the tool
- TestResults (*test-results.md*) — TRX and JUnit results writer, used by the tool

## OTS Tools

- ApiMark (*tools/apimark.md*) — API reference generator for the library packages
- BuildMark (*tools/buildmark.md*) — build-notes documentation tool
- CanvasNet (*tools/canvasnet.md*) — Pandoc filter that renders the document diagrams
- FileAssert (*tools/fileassert.md*) — document and package assertion tool
- LintMark (*tools/lintmark.md*) — Markdown lint and auto-fix tool
- Pandoc (*tools/pandoc.md*) — Markdown-to-HTML conversion tool
- ReqStream (*tools/reqstream.md*) — requirements traceability tool
- ReviewMark (*tools/reviewmark.md*) — file review enforcement tool
- SarifMark (*tools/sarifmark.md*) — SARIF report conversion tool
- SonarMark (*tools/sonarmark.md*) — SonarCloud quality report tool
- SonarScanner (*tools/sonarscanner.md*) — SonarCloud analysis submission tool
- TextLint (*tools/textlint.md*) — spell-checking tool
- VersionMark (*tools/versionmark.md*) — tool-version documentation tool
- WeasyPrint (*tools/weasyprint.md*) — HTML-to-PDF conversion tool
- xUnit (*tools/xunit.md*) — unit-testing framework
- YamlLint (*tools/yamllint.md*) — YAML lint and auto-fix tool

## References

N/A
