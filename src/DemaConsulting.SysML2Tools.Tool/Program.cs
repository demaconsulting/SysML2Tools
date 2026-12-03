// Copyright (c) DEMA Consulting
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using System.Globalization;
using System.Reflection;
using System.Text.Json;
using DemaConsulting.SysML2Tools.Cli;
using DemaConsulting.SysML2Tools.Export;
using DemaConsulting.SysML2Tools.Lint;
using DemaConsulting.SysML2Tools.Query;
using DemaConsulting.SysML2Tools.Render;
using DemaConsulting.SysML2Tools.SelfTest;

namespace DemaConsulting.SysML2Tools;

/// <summary>
///     Main program entry point for the SysML2 Tools.
/// </summary>
internal static class Program
{
    /// <summary>
    ///     Gets the application version string.
    /// </summary>
    /// <remarks>
    ///     The version is read from the <see cref="AssemblyInformationalVersionAttribute"/> via
    ///     reflection on every access. There is no caching; callers that need the value more than
    ///     once should store the result locally.
    /// </remarks>
    public static string Version
    {
        get
        {
            // Get the assembly containing this program
            var assembly = typeof(Program).Assembly;

            // Try to get version from assembly attributes, fallback to AssemblyVersion, or default to 0.0.0
            return assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                   ?? assembly.GetName().Version?.ToString()
                   ?? "0.0.0";
        }
    }

    /// <summary>
    ///     Main entry point for the SysML2 Tools.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    /// <returns>Exit code: 0 for success, non-zero for failure.</returns>
    /// <exception cref="Exception">Thrown when an unexpected error occurs; re-thrown after writing to stderr.</exception>
    /// <remarks>
    ///     The <c>help</c> command is offered the arguments first: it is not an option, so it is answered
    ///     from the help cards before the options are parsed, and <c>--silent</c> and <c>--log</c> do not
    ///     apply to it. Expected failures (see <see cref="IsExpectedError"/>) have their messages written to
    ///     stderr as <c>Error: {message}</c>, and exit code 1 is returned without a stack trace. Any other
    ///     exception is written to stderr and then re-thrown so that the runtime can record it in event logs.
    /// </remarks>
    public static async Task<int> Main(string[] args)
    {
        try
        {
            // Answer the help command from the help cards before the options are parsed
            if (HelpCommand.Default.TryRun(args, out var helpExitCode))
            {
                return helpExitCode;
            }

            // Create context from command-line arguments
            using var context = Context.Create(args);

            // Run the program logic
            await RunAsync(context).ConfigureAwait(false);

            // Return the exit code from the context
            return context.ExitCode;
        }
        catch (Exception ex) when (IsExpectedError(ex))
        {
            // Print expected failures (bad arguments, file or data problems) and return error code
            await Console.Error.WriteLineAsync($"Error: {ex.Message}").ConfigureAwait(false);
            return 1;
        }
        catch (Exception ex)
        {
            // Print unexpected exceptions and re-throw to generate event logs
            await Console.Error.WriteLineAsync($"Unexpected error: {ex.Message}").ConfigureAwait(false);
            throw;
        }
    }

    /// <summary>
    ///     Determines whether an exception is an expected failure that is reported as a plain error.
    /// </summary>
    /// <param name="ex">The exception that reached <see cref="Main"/>. Must not be null.</param>
    /// <returns>
    ///     <see langword="true"/> for argument and operation errors (<see cref="ArgumentException"/>,
    ///     <see cref="InvalidOperationException"/>), file-system errors (<see cref="IOException"/> and its
    ///     subclasses, <see cref="UnauthorizedAccessException"/>), and bad-data errors
    ///     (<see cref="FormatException"/>, <see cref="InvalidDataException"/>, and
    ///     <see cref="JsonException"/> from the JSON the tool reads, such as its compressed standard-library
    ///     data); otherwise <see langword="false"/>.
    /// </returns>
    /// <remarks>
    ///     These failures come from what the user supplied (arguments, files, data), so a one-line
    ///     <c>Error:</c> message and exit code 1 serve the user better than a stack trace and a runtime
    ///     crash code. The ANTLR parsers report syntax errors as diagnostics through their error
    ///     listeners rather than throwing, and the tool has no network code, so no parser-recognition or
    ///     HTTP exception types are listed; a future reader of XML, YAML, or the network adds its
    ///     exception types to this single list. Stateless and thread-safe.
    /// </remarks>
    internal static bool IsExpectedError(Exception ex) =>
        ex is ArgumentException
            or InvalidOperationException
            or IOException
            or UnauthorizedAccessException
            or FormatException
            or InvalidDataException
            or JsonException;

    /// <summary>
    ///     Runs the program logic based on the provided context.
    /// </summary>
    /// <param name="context">The context containing command line arguments and program state.</param>
    /// <remarks>
    ///     Dispatch is priority-ordered: version check first, then help, then self-validation,
    ///     then main tool logic. Only the highest-priority matching action is executed per invocation.
    /// </remarks>
    public static async Task RunAsync(Context context)
    {
        // Priority 1: Version query
        if (context.Version)
        {
            context.WriteLine(Version);
            return;
        }

        // Print application banner
        PrintBanner(context);

        // Priority 2: Help. When the global '--help'/'-h'/'-?' flag was supplied, dispatch is
        // command-aware so 'lint --help'/'render --help'/'query --help'/'export --help' (and
        // 'query <verb> --help') show the short usage of that command or verb instead of the
        // generic top-level usage. The 'help' command itself is answered by HelpCommand in Main
        // before a context exists.
        if (context.Help)
        {
            switch (context.Command)
            {
                case SysmlCommand.Lint:
                    LintCommand.PrintHelp(context);
                    break;

                case SysmlCommand.Render:
                    RenderCommand.PrintHelp(context);
                    break;

                case SysmlCommand.Query:
                    if (context.Query is { } queryOptions)
                    {
                        QueryCommand.PrintVerbHelp(context, queryOptions.Verb);
                    }
                    else
                    {
                        QueryCommand.PrintGeneralHelp(context);
                    }

                    break;

                case SysmlCommand.Export:
                    ExportCommand.PrintHelp(context);
                    break;

                default:
                    PrintTopLevelHelp(context);
                    break;
            }

            return;
        }

        // Priority 3: Self-Validation
        if (context.Validate)
        {
            await Validation.RunAsync(context).ConfigureAwait(false);
            return;
        }

        // Priority 4: Main tool functionality
        await RunToolLogicAsync(context).ConfigureAwait(false);
    }

    /// <summary>
    ///     Prints the application banner.
    /// </summary>
    /// <param name="context">The context for output.</param>
    private static void PrintBanner(Context context)
    {
        context.WriteLine(string.Format(CultureInfo.InvariantCulture, ProgramStrings.Banner_Version, Version));
        context.WriteLine(ProgramStrings.Banner_Copyright);
        context.WriteLine("");
    }

    /// <summary>
    ///     Prints top-level usage information: the command list and global options.
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <remarks>
    ///     The usage ends with the pointer to the <c>help</c> command, so the short usage stays short and
    ///     still tells a reader where the help topics and examples are.
    /// </remarks>
    private static void PrintTopLevelHelp(Context context)
    {
        context.WriteLine(ProgramStrings.TopLevel_Usage);
        context.WriteLine(ProgramStrings.TopLevel_UsageHelp);
        context.WriteLine("");
        context.WriteLine(ProgramStrings.TopLevel_CommandsHeader);
        context.WriteLine(ProgramStrings.TopLevel_CommandLint);
        context.WriteLine(ProgramStrings.TopLevel_CommandRender);
        context.WriteLine(ProgramStrings.TopLevel_CommandQuery1);
        context.WriteLine(ProgramStrings.TopLevel_CommandQuery2);
        context.WriteLine(ProgramStrings.TopLevel_CommandQuery3);
        context.WriteLine(ProgramStrings.TopLevel_CommandExport1);
        context.WriteLine(ProgramStrings.TopLevel_CommandExport2);
        context.WriteLine("");
        context.WriteLine(ProgramStrings.TopLevel_OptionsHeader);
        context.WriteLine(ProgramStrings.TopLevel_OptionVersion);
        context.WriteLine(ProgramStrings.TopLevel_OptionHelp);
        context.WriteLine(ProgramStrings.TopLevel_OptionSilent);
        context.WriteLine(ProgramStrings.TopLevel_OptionValidate);
        context.WriteLine(ProgramStrings.TopLevel_OptionResults);
        context.WriteLine(ProgramStrings.TopLevel_OptionDepth1);
        context.WriteLine(ProgramStrings.TopLevel_OptionDepth2);
        context.WriteLine(ProgramStrings.TopLevel_OptionLog);
        context.WriteLine(ProgramStrings.TopLevel_OptionOutput);
        context.WriteLine(ProgramStrings.TopLevel_OptionFormat1);
        context.WriteLine(ProgramStrings.TopLevel_OptionFormat2);
        context.WriteLine(ProgramStrings.TopLevel_OptionFormat3);
        context.WriteLine(ProgramStrings.TopLevel_OptionView);
        context.WriteLine(ProgramStrings.TopLevel_OptionAuto);
        context.WriteLine(ProgramStrings.TopLevel_OptionElement1);
        context.WriteLine(ProgramStrings.TopLevel_OptionElement2);
        context.WriteLine(ProgramStrings.TopLevel_OptionDirection);
        context.WriteLine(ProgramStrings.TopLevel_OptionKind);
        context.WriteLine(ProgramStrings.TopLevel_OptionName);
        context.WriteLine(ProgramStrings.TopLevel_OptionIncludeStdlib);
        context.WriteLine(ProgramStrings.TopLevel_OptionStrictUnresolved);
        context.WriteLine("");
        context.WriteLine(HelpCommand.Default.Footer);
    }

    /// <summary>
    ///     Runs the main tool logic.
    /// </summary>
    /// <param name="context">The context containing command line arguments and program state.</param>
    private static async Task RunToolLogicAsync(Context context)
    {
        switch (context.Command)
        {
            case SysmlCommand.Lint:
                await LintCommand.RunAsync(context).ConfigureAwait(false);
                break;

            case SysmlCommand.Render:
                await RenderCommand.RunAsync(context).ConfigureAwait(false);
                break;

            case SysmlCommand.Query:
                await QueryCommand.RunAsync(context).ConfigureAwait(false);
                break;

            case SysmlCommand.Export:
                await ExportCommand.RunAsync(context).ConfigureAwait(false);
                break;

            default:
                context.WriteLine(ProgramStrings.NoCommand_Message);
                break;
        }
    }
}
