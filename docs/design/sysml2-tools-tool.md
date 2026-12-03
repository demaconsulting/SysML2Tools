# DemaConsulting.SysML2Tools.Tool

![Tool Structure](ToolView.svg)

## Architecture

The `DemaConsulting.SysML2Tools.Tool` is a command-line application built on .NET. It is structured as one
system containing one top-level unit (`Program`) and seven subsystems (`Cli`, `Lint`, `Render`,
`Query`, `Export`, `SelfTest`, `Utilities`):

```mermaid
flowchart TD
    Program
    subgraph Cli
        Context
        HelpCommand
    end
    subgraph Lint
        LintCommand
    end
    subgraph Render
        RenderCommand
    end
    subgraph Query
        QueryCommand
    end
    subgraph Export
        ExportCommand
    end
    subgraph SelfTest
        Validation
    end
    subgraph Utilities
        PathHelpers
        DiagnosticFormatter
    end
    Program --> Context
    Program --> LintCommand
    Program --> RenderCommand
    Program --> HelpCommand
    HelpCommand --> HelpCards
    Program --> QueryCommand
    Program --> ExportCommand
    Program --> Validation
    Validation --> Program
    Validation --> PathHelpers
    Context --> PathHelpers
    RenderCommand --> PathHelpers
    QueryCommand --> PathHelpers
    ExportCommand --> PathHelpers
    LintCommand --> DiagnosticFormatter
    RenderCommand --> DiagnosticFormatter
    QueryCommand --> DiagnosticFormatter
```

`Program` is the entry point. It first offers the arguments to `HelpCommand` in the `Cli`
subsystem, which answers the `help` command from the built-in help cards (served by the
HelpCards OTS library); otherwise it creates a `Context` from the `Cli` subsystem, dispatches to
`LintCommand` when the `lint` subcommand is passed, dispatches to `RenderCommand` when the
`render` subcommand is passed, dispatches to `QueryCommand` when the `query` subcommand is passed,
dispatches to `ExportCommand` when the `export` subcommand is passed, dispatches to
`Validation` when `--validate` is passed, and returns the exit code from
`Context`. `Validation` calls `Program.Run` recursively to exercise the tool during
self-testing, and uses `PathHelpers` to construct safe temporary file paths. `Context`,
`Validation`, `RenderCommand`, `QueryCommand`, and `ExportCommand` use `PathHelpers` to create
the folder of every output file before writing it. `LintCommand`,
`RenderCommand`, and `QueryCommand` format every diagnostic they print with
`DiagnosticFormatter`, so all three report diagnostics identically.

## External Interfaces

**Command-Line Interface**: The primary input interface for tool invocation.

- *Type*: CLI.
- *Role*: Consumer (the host environment invokes the system with command-line arguments).
- *Contract*: Accepts the `help` command as the first argument (see Help Command below), or the arguments
  `-v`/`--version`, `-?`/`-h`/`--help`, `--silent`, `--validate`, `--results <file>`, `--result <file>` (legacy alias
  for `--results`), `--depth <n>` (Markdown heading depth, shared by `--validate` and `query`), `--heading <text>`
  (Markdown heading text override, shared by `query`), and `--log <file>`. Accepts
  `lint [--strict-unresolved] <patterns...>` as a subcommand that invokes lint mode. Accepts
  `render [options] <patterns...>` (`--walk-depth <n>` controls diagram-nesting depth; `--strict-unresolved`) as a
  subcommand that renders diagrams. Accepts `<subcommand> --help`, which prints the short usage of that subcommand.
  Accepts `query <verb> [options] <patterns...>` (12 verbs; `--element`/`-e`, `--format`, `--direction`, `--kind`,
  `--name`, `--include-stdlib`, `--walk-depth` (bounded-traversal depth, meaningful only for the `impact` verb, applied
  uniformly to every relationship kind and unlimited when omitted), `--strict-unresolved` options). Accepts
  `export [options] <patterns...>` (`--format json|jsonl`, `--output <file>`, `--include-stdlib`, `--strict-unresolved`
  options) which dumps the resolved semantic model (declarations, edges, diagnostics) as JSON or JSON Lines. Returns
  exit code 0 for success and 1 for failures.
- *Constraints*: Unknown arguments cause exit code 1 and an error message on stderr. An option
  that takes a value treats another option name of the tool in place of the value as a missing
  value (`--log --silent` is an error, not a log file named `--silent`); any other value,
  including one that starts with `-`, is accepted.
  *Error reporting and `--silent`/`--log`*: argument errors, and a log file that cannot be
  opened, are found while the `Context` is being created, before `--silent` and `--log` take
  effect, so they are always printed to stderr and never logged. Every error found after that
  is reported through `Context.WriteError`: `--silent` hides it from the console, `--log`
  records it, and the exit code is 1 either way. The one exception is an argument value that a
  command checks only when it runs (such as an unsupported `--format` value or a missing
  `--element`): it is still an argument error, raised as an `ArgumentException` that escapes to
  `Program.Main`, so it is printed to stderr as `Error: {message}` and never logged, like the
  argument errors found while parsing.
  `--strict-unresolved` is accepted by `lint`, `render`, `query`, and `export`: unresolved
  references (a Warning diagnostic by default) become errors. Because load errors are written
  through `Context.WriteError`, `lint`, `render`, and `query` exit 1 for a model with unresolved
  references only when the flag is given — `render` and `query` still report the errors, continue,
  and produce their output. `export` prints no load diagnostics and keeps exit code 0; it reports
  them only in the JSON `Diagnostics` (`Severity` Warning by default, Error with the flag).

**Help Command**: Built-in help, answered from help cards embedded in the tool assembly.

- *Type*: CLI.
- *Role*: Provider.
- *Contract*: `sysml2tools help` prints the topic index and `sysml2tools help <topic>` prints a
  topic card with its examples. `sysml2tools help <command>` (the same as
  `sysml2tools help commands <command>`) prints the card of a subcommand, and
  `sysml2tools help query <verb>` the card of a query verb. HelpCards adds `--example`,
  `--search`, and `--json`. Returns exit code 0 for success, 2 for a wrong help argument or an
  unknown topic, and 70 for a defective card catalog.
- *Constraints*: `help` must be the first argument. It is answered before the options are parsed,
  so `--silent` and `--log` do not apply and no banner is printed.

**Standard Output**: Normal program output written to `Console.Out`.

- *Type*: Standard I/O.
- *Role*: Provider.
- *Contract*: Writes version, banner, help text, validation summary, or demo message depending
  on the flags provided. Suppressed when `--silent` is active; the log file still receives all
  output.
- *Constraints*: Human-readable text; no machine-parseable format contract.

**Standard Error**: Error message output written to `Console.Error`.

- *Type*: Standard I/O.
- *Role*: Provider.
- *Contract*: Writes error messages in red when a failure occurs. Errors reported through the
  context are suppressed when `--silent` is active, but the exit code is still set to 1;
  argument errors are always written (see *Error reporting* under Command-Line Interface).
- *Constraints*: Color output requires a terminal that supports `ConsoleColor`.

**Log File**: Optional persistent output file.

- *Type*: File.
- *Role*: Provider.
- *Contract*: When `--log <file>` is supplied, all `Context.WriteLine` and `Context.WriteError`
  output is written to the file regardless of `--silent`. The file is truncated at open, and its
  folder is created when it does not exist.
- *Constraints*: The path must be writable; failure to create the folder or open the file raises
  an `InvalidOperationException` and causes exit code 1.

**Results File**: Optional self-validation results file.

- *Type*: File.
- *Role*: Provider.
- *Contract*: When `--results <file>` is supplied alongside `--validate`, self-validation results
  are serialized to the file. Extension `.trx` selects MSTest TRX format; `.xml` selects JUnit
  XML format. The folder of the file is created when it does not exist.
- *Constraints*: Any other extension causes an error message and exit code 1; no file is written.
  A folder that cannot be created, or a file that cannot be written, is reported through
  `Context.WriteError` and causes exit code 1.

**Command Output Files**: The diagram files of `render` and the `--output` files of `query` and
`export`.

- *Type*: File.
- *Role*: Provider.
- *Contract*: `render --output <folder>` writes one diagram file per view into the folder (the
  current folder by default); `query --output <file>` and `export --output <file>` write the
  result to the file instead of stdout. The output folder is created when it does not exist.
- *Constraints*: A folder that cannot be created, or a file that cannot be written, is reported
  through `Context.WriteError` as `{command}: failed to write output file '{path}': {detail}`
  and causes exit code 1.

## Dependencies

- **DemaConsulting.SysML2Tools**: provides `WorkspaceParser`, `WorkspaceParseResult`, and
  `SysmlDiagnostic` for SysML v2 parsing in the Lint subsystem.
- **DemaConsulting.TestResults** (runtime OTS): provides `TestResults`, `TestResult`, and `TestOutcome` for
  accumulating self-validation results, and `TrxSerializer` and `JUnitSerializer` for writing results files
  (see *TestResults*, the OTS integration design).
- **DemaConsulting.Rendering.Svg** and **DemaConsulting.Rendering.CanvasNet** (runtime OTS): the SVG and PNG
  renderers that the render command selects (see *DemaRendering*, the OTS integration design).
- **DemaConsulting.HelpCards** (runtime OTS): loads, validates, and serves the built-in help cards for the
  `help` command (see *HelpCards*, the OTS integration design).
- **SysML2Tools** (Shared Package): the previous release of this tool, used only in CI to lint and render the
  architecture model; it is not referenced by the Tool system at run time (see *SysML2Tools Shared Package
  Design*).

## Risk Control Measures

N/A - not a safety-classified software item.

## Data Flow

1. The host environment starts the tool process and passes command-line arguments to
   `Program.Main`.
2. `Program.Main` offers the arguments to `HelpCommand.TryRun`. When the first argument is
   `help`, the help command builds the card catalog, writes its answer to the console, and
   `Program.Main` returns its exit code. Any other first argument returns at once without
   building the catalog.
3. `Program.Main` calls `Context.Create(args)`, which parses the arguments and opens the log
   file if `--log` was specified, creating its folder when needed. An `ArgumentException` or
   `InvalidOperationException` at this point is caught, written to stderr, and causes exit code 1.
4. `Program.Run(context)` inspects the parsed flags and dispatches to one handler:
   - `--version` flag → `context.WriteLine(Version)`, then return.
   - Otherwise, `PrintBanner` is called first; then:
     - `--help` flag → `PrintTopLevelHelp(context)`, which ends with the pointer to the help
       command, or the short usage of the selected subcommand; then return.
     - `lint` subcommand → `LintCommand.Run(context)`.
     - `--validate` flag → `Validation.Run(context)`.
     - No flags → `RunToolLogic(context)`.
5. `Program.Main` returns `context.ExitCode` (0 if no errors were reported, 1 otherwise). An
   expected failure that escapes to `Program.Main` (an argument, operation, file-system, or
   bad-data exception; see `Program.IsExpectedError`) is written to stderr as `Error: {message}`
   and causes exit code 1; any other exception is written as `Unexpected error: {message}` and
   re-thrown.

## Design Constraints

- Platform: targets net10.0 framework compatibility specifications on Windows, Linux, and macOS.
- Threading: single-threaded console application; no shared mutable state between invocations.
- Immutability: `Context` properties are set once at construction via `init` accessors and are
  read-only thereafter.
- Resource lifecycle: `Context` implements `IDisposable`; callers must dispose it to flush and
  close any open log file handle.
- Path safety: all caller-supplied path components are validated by `PathHelpers.SafePathCombine`
  before file-system use.
- Output folders: every output file path (log, results, and the `render`, `query`, and `export`
  outputs) is passed to `PathHelpers.CreateParentDirectory` before the file is written, so a
  missing folder is created the same way for every output.
- Localization: `Program`, `Lint`, `Render`, `Query`, and `Export`'s banner/help text
  (everything printed by
  `PrintBanner`/`PrintTopLevelHelp`/`PrintHelp`/`PrintGeneralHelp`/`PrintVerbHelp`) is
  sourced from per-subsystem `.resx` files via hand-written `ResourceManager` accessor classes
  (`ProgramStrings`, `LintStrings`, `RenderStrings`, `QueryStrings`, `ExportStrings`), so a
  future non-English
  locale can be added with zero code changes (see
  `docs/design/sysml2-tools-tool/program.md`). Operational/diagnostic messages (progress
  lines, error messages) remain plain string literals and are explicitly out of scope for
  this localization mechanism.
