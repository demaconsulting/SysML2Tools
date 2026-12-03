# Shared Package Verification

This section documents the verification evidence for the Shared Package used by the SysML2Tools
build pipeline. The Shared Package is an earlier released version of SysML2Tools itself, consumed as a
CI dependency of its own build pipeline.

## Verification Strategy

The Shared Package is verified by two complementary layers of evidence. First, the CI pipeline runs
`dotnet sysml2tools --validate --results artifacts/sysml2tools-self-validation.trx`, exercising the
built-in self-validation suite of the released tool and recording functional test results for
ReqStream. The requirements use the `sysml2tools-self-validation@` source filter, so the results of the
in-repository build, which emits self-validation tests with the same names, are not counted as evidence
for the Shared Package.

Second, the released tool lints the real architecture model in `lint.ps1` and renders its views for
the Design document in CI, where FileAssert checks the rendered overview diagram. If the tool were
non-functional, these steps would fail the build. A passing CI build therefore constitutes transitive
evidence that the released tool linted and rendered the model correctly.

Per-package verification details, test scenarios, and requirements mappings are documented in the
individual files under `docs/verification/shared/`.

## Qualification Evidence

The self-validation TRX file (`artifacts/sysml2tools-self-validation.trx`) and the FileAssert results
produced during CI are consumed by `reqstream --enforce` to confirm that all named test scenarios have
a recorded passing result.

## Regression Approach

When the Shared Package version is updated, the following steps apply:

1. Update the version reference in the tool manifest (`.config/dotnet-tools.json`).
2. Run the full CI pipeline. The self-validation tests, the model lint, and the diagram rendering must
   pass.
3. Confirm that `reqstream --enforce` reports no unmet requirements.
4. If any step fails, investigate whether the version change introduced a breaking change affecting the
   features used by this project, and resolve it before merging the update.

## Shared Packages

The following Shared Package is used by SysML2Tools and is verified in this section:

- **SysML2Tools** (*sysml2tools.md*) — lints the SysML2 architecture model and renders its views;
  verified by self-validation tests and transitive pipeline evidence.
