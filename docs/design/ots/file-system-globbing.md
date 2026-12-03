## FileSystemGlobbing

This document describes the integration and usage design for the `FileSystemGlobbing` OTS software item
(the `Microsoft.Extensions.FileSystemGlobbing` NuGet package).

### Purpose

FileSystemGlobbing matches the include and exclude glob patterns, including recursive `**` segments, that
the commands of the tool take as input file arguments.

### Features Used

- **`Matcher`** — case-insensitive include and exclude patterns matched against a directory

### Integration Pattern

`GlobFileCollector` is the only unit that uses the package. For each glob pattern it creates a `Matcher`
for the static root of the pattern and collects the matched files; literal paths, the ordering of
inclusions and exclusions, extension filtering, sorting, and deduplication are handled by
`GlobFileCollector` itself. A `Matcher` holds no external resources and needs no disposal.
