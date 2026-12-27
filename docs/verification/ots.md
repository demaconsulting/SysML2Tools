# OTS Software Verification

This section provides verification evidence for all Off-The-Shelf (OTS) software items
used by the SysML2 Tools.

## Scope

Each OTS item is verified by one of the following:

- **Runtime OTS items** ship with the product and are verified by integration tests of the
  repository that exercise the real package
- **OTS tools** never ship and are verified by the evidence they produce in CI: the tool's own
  self-validation suite (where the tool supports `--validate`), FileAssert assertions on the
  documents or packages the tool produces, or, for xUnit, the test run itself

Internal OTS design is out of scope; only integration and usage evidence is documented.

## Runtime OTS Items

- ANTLR4 (*antlr4.md*) — ANTLR4 runtime (Antlr4.Runtime.Standard)
- DemaConsulting.Rendering (*dema-rendering.md*) — layout intermediate representation, layered
  layout algorithm, and SVG/PNG renderers
- FileSystemGlobbing (*file-system-globbing.md*) — glob matcher
- HelpCards (*help-cards.md*) — built-in help library
- TestResults (*test-results.md*) — TRX and JUnit results writer

The architecture model is linted and rendered by the SysML2Tools tool built from this repository, which is
verified by the repository's own tests and self-validation rather than as an OTS item.

## OTS Tools

- ApiMark (*tools/apimark.md*) — API reference generator for the library packages
- BuildMark (*tools/buildmark.md*) — build-notes documentation tool
- CanvasNet (*tools/canvasnet.md*) — hero image rendering and comparison tool
- FileAssert (*tools/fileassert.md*) — document and package assertion tool
- LintMark (*tools/lintmark.md*) — Markdown lint and auto-fix tool
- PrintMark (*tools/printmark.md*) — Markdown-to-PDF document compiler
- ReqStream (*tools/reqstream.md*) — requirements traceability tool
- ReviewMark (*tools/reviewmark.md*) — file review enforcement tool
- SarifMark (*tools/sarifmark.md*) — SARIF report conversion tool
- SbomMark (*tools/sbommark.md*) — package SBOM generation and checking tool
- SonarMark (*tools/sonarmark.md*) — SonarCloud quality report tool
- SonarScanner (*tools/sonarscanner.md*) — SonarCloud analysis submission tool
- TextLint (*tools/textlint.md*) — spell-checking tool
- VersionMark (*tools/versionmark.md*) — tool-version documentation tool
- xUnit (*tools/xunit.md*) — unit-testing framework
- YamlLint (*tools/yamllint.md*) — YAML lint and auto-fix tool
