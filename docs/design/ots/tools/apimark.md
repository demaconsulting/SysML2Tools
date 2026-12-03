## ApiMark

This document describes the integration and usage design for the `ApiMark` OTS software item.

### Purpose

ApiMark (`DemaConsulting.ApiMark.MSBuild`) generates a compact Markdown API reference of each library
assembly from its XML documentation comments, so consumers, including AI agents, can discover the public
types and members from the package itself.

### Features Used

- Markdown API reference generation during the build
- Packing of the generated `api/` folder into the NuGet package (`ApiMarkPackDocs`)

### Integration Pattern

ApiMark is a private build-time package reference (`PrivateAssets="All"`) of the Core, Language, and Stdlib
library projects, so it never flows to consumers. It runs during every build and `dotnet pack` bundles its
output into each library package. After the CI build job packs the packages,
`dotnet fileassert package` asserts that each library package contains the API reference
(`ApiMark_NuGetPackagesContainDocs`), and stores the results as OTS evidence.
