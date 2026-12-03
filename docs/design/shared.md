# Shared Package Integration Design

SysML2Tools uses one Shared Package from within the same program: an earlier released version of
itself. This section describes the integration strategy and usage design for this package.

## Integration Strategy

A **Shared Package** is a software package produced by the same program, consumed as a pinned
released version rather than built from source. Unlike an OTS item, a Shared Package is developed
in-house; unlike in-scope source code, the consuming repository references its advertised features
rather than its internal design.

SysML2Tools consumes a previous release of its own tool as a .NET local tool installed via `.config/dotnet-tools.json`.
This is a deliberate practice of using the tool on its own repository: the CI pipeline uses a stable released build of
the tool to lint and render the architecture model of the in-development build, while the in-development build is what
produces the next release. The Shared Package is modeled in `docs/sysml2/model/shared.sysml` as a part of the Tool
system; it is never shipped with the delivered packages.

## Shared Package Summary

| Package | Role |
| :--- | :--- |
| SysML2Tools | Lints the SysML2 architecture model and renders its views for the Design document |

## Per-Package Design

Detailed integration design is provided in the following section of this document:

- See *SysML2Tools Shared Package Design* for the model lint and render tool.
