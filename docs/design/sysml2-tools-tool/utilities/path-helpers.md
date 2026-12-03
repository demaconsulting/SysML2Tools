### PathHelpers

![Tool Utilities Structure](ToolUtilitiesView.svg)

#### Purpose

`PathHelpers` is a static utility class for file paths. Its responsibility is to prepare paths
safely: it combines two path segments while verifying that the result does not escape the base
directory, protecting callers from string-level path-traversal attacks, and it creates the
missing folder of an output file before the file is written.

#### Data Model

`PathHelpers` holds no instance state. The class is `internal static` with no fields or
properties. `SafePathCombine` performs no file-system I/O; `CreateParentDirectory` creates
folders on the file system.

#### Key Methods

**SafePathCombine**: Safely combines a base path and a relative path.

- *Parameters*: `string basePath` — the base directory path; `string relativePath` — the
  relative path to append.
- *Returns*: `string` — the pre-resolved combined path (preserves the caller's
  relative/absolute style).
- *Preconditions*: Both `basePath` and `relativePath` are non-null.
- *Postconditions*: The returned path, when resolved to absolute form, is contained within
  `basePath`.

Validation steps: (1) reject null inputs via `ArgumentNullException.ThrowIfNull`; (2) call
`Path.Combine(basePath, relativePath)` to produce the candidate path; (3) resolve both
`basePath` and the candidate to absolute form with `Path.GetFullPath`; (4) compute
`Path.GetRelativePath(absoluteBase, absoluteCombined)` and reject if the result equals `".."`,
starts with `".."` followed by a directory separator character, or is itself rooted (absolute);
(5) return the pre-resolved `combinedPath` from step 2.

The containment check uses `Path.GetRelativePath` rather than string inspection to handle root
paths, platform case-sensitivity, and directory-separator normalization natively. The `".."`
check treats a double-dot segment as escaping only when it is the entire relative result or is
followed by a directory separator, avoiding false positives for valid names such as `"..data"`.

**CreateParentDirectory**: Creates the folder that will hold an output file.

- *Parameters*: `string filePath` — path of the output file, absolute or relative to the
  current directory.
- *Returns*: `void`.
- *Preconditions*: `filePath` is non-null and not empty or blank.
- *Postconditions*: The folder of `filePath` exists; the file itself is not created.

Steps: (1) reject a null, empty, or blank path via `ArgumentException.ThrowIfNullOrWhiteSpace`;
(2) resolve the path with `Path.GetFullPath` and take its folder with `Path.GetDirectoryName`,
returning when there is none (a root path); (3) call `Directory.CreateDirectory`, which creates
every missing folder and leaves an existing folder unchanged. Every output path the tool writes
passes through this method, so a missing output folder is handled in one place.

#### Error Handling

`SafePathCombine` throws `ArgumentNullException` for null inputs. It throws `ArgumentException`
(`"Invalid path component: {relativePath}"`) when the combined path escapes the base directory.
`NotSupportedException` and `PathTooLongException` may propagate from underlying BCL path
operations (`Path.Combine`, `Path.GetFullPath`). No logging or error accumulation is performed;
callers receive exceptions directly.

`CreateParentDirectory` throws `ArgumentNullException` for a null path and `ArgumentException`
for an empty or blank path, and propagates `ArgumentException` (invalid path), `IOException`
(for example, a file has the folder's name), `UnauthorizedAccessException`, and
`NotSupportedException` from the BCL. It does not report errors itself; callers turn these
exceptions into an error message and exit code 1.

#### Dependencies

- **.NET BCL** — `Path`, `Directory`, `ArgumentNullException`, and related types are the only
  dependencies.
  No other tool units or subsystems are used.

#### Callers

- **Validation** — calls `PathHelpers.SafePathCombine` to construct log file paths and
  temporary directory paths during self-validation test execution, and
  `PathHelpers.CreateParentDirectory` before writing the results file.
- **Context** — calls `PathHelpers.CreateParentDirectory` before opening the log file.
- **RenderCommand** — calls `PathHelpers.CreateParentDirectory` before writing each diagram file.
- **QueryCommand** and **ExportCommand** — call `PathHelpers.CreateParentDirectory` before
  writing the `--output` file.
