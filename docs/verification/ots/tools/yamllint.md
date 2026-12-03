## YamlLint Verification

This document provides the verification evidence for the `YamlLint` OTS software item.

### Required Functionality

DemaConsulting.YamlLint.Tool reports YAML files that violate the rules configured in `.yamllint.yaml`
and repairs fixable formatting problems in place. `lint.ps1` runs it in the CI quality-checks job, so a
successful pipeline run is evidence that every YAML file of the repository passed YamlLint.

### Verification Approach

The quality-checks job runs `dotnet yamllint --validate --results artifacts/yamllint-self-validation.trx`,
exercising the built-in self-validation suite and recording the results for ReqStream. The same job then runs
`lint.ps1 -All`, which runs `dotnet yamllint .` against the repository and fails the build on any reported
problem.

### Test Scenarios

#### YamlLintTool_LintDetectsProblems

**Scenario**: Self-validation lints a file with known problems.

**Expected**: The problems are reported and the tool exits with a non-zero code.

**Requirement coverage**: `SysML2Tools-OTS-YamlLint-Lint`.

#### YamlLintTool_LintAcceptsCleanFile

**Scenario**: Self-validation lints a clean file.

**Expected**: No problem is reported and the tool exits with code 0.

**Requirement coverage**: `SysML2Tools-OTS-YamlLint-Lint`.

#### YamlLintTool_LintHonorsConfiguration

**Scenario**: Self-validation lints with a configuration that changes the level of one rule and disables another.

**Expected**: The configured rule levels apply.

**Requirement coverage**: `SysML2Tools-OTS-YamlLint-Lint`.

#### YamlLintTool_FixRepairsProblems

**Scenario**: Self-validation runs `--fix` on a copy of a file with fixable problems.

**Expected**: The problems are repaired and the file then lints clean.

**Requirement coverage**: `SysML2Tools-OTS-YamlLint-Fix`.
