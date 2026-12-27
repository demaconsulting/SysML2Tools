## SbomMark

This document describes the integration and usage design for the `SbomMark` OTS software item.

### Purpose

SbomMark (`DemaConsulting.SbomMark.MSBuild` and `DemaConsulting.SbomMark.Tool`) is chosen to give each
package of the repository (the Core, Language, and Stdlib libraries and the Tool) its software bill of
materials (SBOM): a CycloneDX 1.6 and an SPDX 2.3 document that describe the package, the components it
contains, and the files it ships. Consumers of the packages can use them to inventory their dependencies
and match them against vulnerability data. The packages ship the runtime packages they reference (ANTLR4,
the DEMA Consulting rendering libraries, HelpCards, and TestResults) together with their transitive
dependencies, so the SBOMs list each of them; the build-time packages are listed only as components that
do not ship.

### Features Used

- Generation of the SBOMs during `dotnet pack`, embedded in each package at
  `_manifest/cyclonedx_1.6/manifest.cdx.json` and `_manifest/spdx_2.3/manifest.spdx.json`
- Package verification (`sbommark verify`), which compares every file of a package with the files that
  its SBOM lists
- Conformance checking (`sbommark check --profile ntia-2021`), which evaluates an SBOM against the NTIA
  2021 minimum elements
- Extraction (`sbommark extract`), which writes the embedded SBOMs as standalone files that carry the
  SHA-512 of the package, for the release assets
- The dependency report (`sbommark report`), which lists the shipped and the build-time components for
  the Build Notes
- Built-in self-validation suite (`--validate`)

### Integration Pattern

The MSBuild extension is a build-time package reference of each packable project
(`PrivateAssets="all"`), so it never becomes a dependency of a package. The identity of a package in its
SBOM comes from the nuspec of the package, and its supplier defaults to the package authors. The settings
the four projects share are in `src/Directory.Build.props`: `SbomMarkConformance` is `ntia-2021`, so that
`dotnet pack` evaluates the same conformance profile as the CI gate; `SbomMarkRandomIdentity` is `true` and
`SbomMarkNamespaceBaseUri` is `https://github.com/demaconsulting/SysML2Tools/sbom`, so that every pack gives
its SBOMs a random SPDX document namespace and CycloneDX serial number under a namespace base that the
repository owns: the default identity, derived from the package name and version, would be shared by the
packages of the three CI operating systems and by every rebuild of a version. The file also lists `SBM3046`
and `SBM3049` in `WarningsNotAsErrors`, so that a stale license review stays a visible warning and does not
fail a dependency bump. None of the shipped dependencies needs a reviewed license conclusion for the NTIA
2021 gate, so the repository declares no `SbomMarkConclude` item; the informational BSI TR-03183-2 status
lists the components that have no concluded license.

The `sbommark` command is also consumed as a dotnet tool restored from the tool manifest. The CI build job
runs `dotnet sbommark --validate --results artifacts/sbommark-self-validation-{os}.trx` before the build.
After `dotnet pack` it loops over the packages in `artifacts/packages/*.nupkg` and, for each one, runs
`dotnet sbommark verify <package>` and `dotnet sbommark check <package> --profile ntia-2021`, which fail
the build on any finding. A further informational step runs
`dotnet sbommark check <package> --profile bsi-tr-03183-2` for each package and never fails the job. The
build job then runs `dotnet sbommark extract <package> --output artifacts/packages` for each package, and
`dotnet fileassert --results artifacts/fileassert-sbommark-{os}.trx sbommark`, which asserts that every
package contains both SBOMs and that the extraction wrote one `<package>.<version>.cdx.json` and one
`.spdx.json` for each, and stores the results as OTS evidence. The job uploads the extracted files with the
packages, so that the release attaches them as assets. The documentation job runs
`dotnet sbommark report <package> --depth 1 --dependencies all --group license --build-dependencies` on the
Tool package of the Linux build, which is the package that the release publishes and which ships every
library of the repository, and includes the result in the Build Notes; its FileAssert `build-notes`
assertions check that the report lists the build-time components. Each invocation is a single process call
with no persistent state.
