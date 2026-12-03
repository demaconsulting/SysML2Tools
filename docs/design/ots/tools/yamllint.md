## YamlLint

This document describes the integration and usage design for the `YamlLint` OTS software item.

### Purpose

YamlLint (`DemaConsulting.YamlLint.Tool`) is chosen to lint and auto-fix the YAML files of the repository
(workflows, requirements, review, and tool configuration). It reads the existing `.yamllint.yaml` unchanged
and runs on .NET, so the toolchain needs no Python environment.

### Features Used

- YAML linting against the rules in `.yamllint.yaml` (`dotnet yamllint .`)
- In-place repair of fixable problems with LF line endings (`--fix`)
- Built-in self-validation suite (`--validate`)

### Integration Pattern

YamlLint is consumed as a dotnet tool restored from the tool manifest. `lint.ps1` runs `dotnet yamllint .`
and fails the lint gate on any reported problem; developers run `fix.ps1`, which runs
`dotnet yamllint --fix` on the changed YAML files, or on the whole repository. CI only lints. The `ignore`
globs of `.yamllint.yaml` exclude vendored and generated YAML in both cases. Tool qualification evidence is
produced in the quality-checks job by `dotnet yamllint --validate --results artifacts/yamllint-self-validation.trx`.
