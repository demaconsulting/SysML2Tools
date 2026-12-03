## TextLint

This document describes the integration and usage design for the `TextLint` OTS software item.

### Purpose

TextLint (`DemaConsulting.TextLint.Tool`) spell-checks the documentation, configuration, and source files of
the repository, so spelling errors do not reach the release documents.

### Features Used

- Spell checking of the files selected by the `files` globs of `.textlint.yaml`
- The technical-term dictionary of `.textlint.yaml`
- Built-in self-validation suite (`--validate`)

### Integration Pattern

TextLint is consumed as a dotnet tool restored from the tool manifest. `lint.ps1` runs it with the settings
of `.textlint.yaml` and fails the lint gate on any reported issue. Tool qualification evidence is produced in
the quality-checks job by `dotnet textlint --validate --results artifacts/textlint-self-validation.trx`.
