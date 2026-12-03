## SysML2Tools Shared Package Design

DemaConsulting.SysML2Tools.Tool is the tool developed by this project. An earlier released version of it lints, renders,
and queries the repository's SysML2 architecture model under `docs/sysml2/` in this project's own CI pipeline. Because
this repository uses its own published package, it is classified as a **Shared Package** rather than OTS. The published
release at the version pinned in `.config/dotnet-tools.json` is a different artifact from the in-repository build that
this project develops and tests, so the model is always checked by a stable, independent copy of the tool.

### Advertised Features Consumed

The following advertised features of the released SysML2Tools package are consumed by this project.
Lint and render each correspond to a requirement in the SysML2Tools Shared Package Software
Requirements:

| Requirement | Feature Consumed |
| :--- | :--- |
| `SysML2Tools-Shared-SysML2Tools-Lint` | `lint` loads a valid model without reporting errors |
| `SysML2Tools-Shared-SysML2Tools-Render` | `render --format svg` draws the declared views as SVG files |

- **Lint** (`lint --strict-unresolved 'docs/sysml2/**/*.sysml'`) — reports syntax errors and, with
  `--strict-unresolved`, unresolved references as errors, and other problems (such as duplicate root
  packages) as warnings, without producing output files. Warnings do not change its exit code, so
  `lint.ps1` also captures the output and fails on any `warning:` line (see Integration Pattern).
- **Render** (`render --strict-unresolved --format svg`) — renders every view declared in
  `docs/sysml2/views/design-views.sysml` to an SVG file named after the view (for example
  `SoftwareStructureView.svg`). A general view draws an exposed part definition's part usages as
  diamond-linked part nodes and each `dependency` as a dashed `«depend»` edge, which the views are
  scoped to keep readable at document width.
- **Query** (`query list`, `query describe`, `query dependencies`) — answers structure questions
  directly from the model, so agents and reviewers can navigate the software items without reading
  source code. It is a convenience for development and carries no requirement.
- **Self-validation** (`--validate --results`) — runs a lint self-test and a render self-test
  against built-in model fixtures and writes a TRX result that provides the evidence for the
  requirements above.

### Integration Pattern

SysML2Tools is installed as a .NET local tool via `.config/dotnet-tools.json` and invoked as
`dotnet sysml2tools` from two places: `lint.ps1` runs
`dotnet sysml2tools lint --strict-unresolved 'docs/sysml2/**/*.sysml'` as an early-detection lint gate
(failing on a non-zero exit code, which includes unresolved references, and on any remaining `warning:`
line in the output, so the model must lint with zero errors and zero warnings), and the
design-document section of `.github/workflows/build.yaml` runs the following command

```pwsh
dotnet sysml2tools render --strict-unresolved `
  --output docs/design/generated --format svg `
  'docs/sysml2/common/**/*.sysml' `
  'docs/sysml2/model/**/*.sysml' `
  'docs/sysml2/views/design-views.sysml'
```

immediately before Pandoc compiles the Design document. FileAssert then asserts that the rendered
`SoftwareStructureView.svg` file exists in `docs/design/generated/` and is well-formed XML, before
Pandoc embeds it in the compiled document. Each invocation is a stateless CLI run with no
configuration object beyond its command-line arguments. The same CI job also runs
`dotnet sysml2tools --validate --results artifacts/sysml2tools-self-validation.trx` to record the
self-validation evidence consumed by ReqStream. The published SysML2Tools tool is not referenced by the
delivered SysML2Tools packages.

### Assumptions

- The released package's self-validation test names (`SysML2Tools_LintSelfTest`,
  `SysML2Tools_RenderSvgSelfTest`) remain stable across patch versions and are present in the TRX output
  produced by `--validate`.
- The `--results` flag produces a valid TRX file parseable by ReqStream.
- The `lint`, `render`, and `query` commands and the `--strict-unresolved` option behave as documented
  in the SysML2Tools User Guide for the version pinned in `.config/dotnet-tools.json`.
- The tool exits non-zero when linting or rendering finds an error, causing CI to fail immediately.
