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

namespace DemaConsulting.SysML2Tools.Cli;

/// <summary>
///     Shared value-extraction primitives used by <see cref="GlobalArgumentParser"/> and every
///     per-command argument parser. Kept intentionally minimal: option-value extraction only, not
///     command scoping or dispatch (each command owns its own recognized-flag switch).
/// </summary>
internal static class CliArgumentHelpers
{
    /// <summary>
    ///     Every option name the tool accepts, global or command-scoped; keep in step with
    ///     <see cref="GlobalArgumentParser"/>, the <c>lint</c>, <c>render</c>, and <c>export</c>
    ///     argument parsers, <c>QueryCliArgumentParser</c>, and Core's <c>QueryArgumentParser</c>.
    /// </summary>
    /// <remarks>
    ///     An option that takes a value must not swallow another option of the tool as that value
    ///     (for example <c>--log --silent</c>, or <c>render --view --auto</c>), so the next token is
    ///     checked against this exact list. Other values that start with <c>-</c> are still accepted.
    ///     The list spans every command because the global options are parsed first and may appear
    ///     anywhere on the command line, so any option of the tool can follow a value-taking option.
    /// </remarks>
    private static readonly HashSet<string> KnownOptions = new(StringComparer.Ordinal)
    {
        // Global options (GlobalArgumentParser)
        "-v", "--version",
        "-?", "-h", "--help",
        "--silent",
        "--validate",
        "--log",
        "--results", "--result",
        "--depth",

        // Command-scoped options shared by several commands
        "--strict-unresolved",
        "--output",
        "--format",
        "--filter",
        "--walk-depth",
        "--include-stdlib",

        // Render options (RenderArgumentParser)
        "--view", "--auto", "--view-type", "--view-target",

        // Query options (Core QueryArgumentParser)
        "--element", "-e", "--direction", "--kind", "--name", "--heading", "--include-connections",

        // Export options (ExportArgumentParser)
        "--target"
    };

    /// <summary>
    ///     Gets a required string argument value, advancing <paramref name="index"/> past it.
    /// </summary>
    /// <param name="arg">The flag token that requires the value (used in error messages).</param>
    /// <param name="args">All arguments in the current parsing scope.</param>
    /// <param name="index">
    ///     The index of the value to read; advanced by one on success.
    /// </param>
    /// <param name="description">Description of what's required, used in error messages.</param>
    /// <returns>The argument value.</returns>
    /// <remarks>
    ///     A token that is one of the tool's own option names (an exact match) is treated as a
    ///     missing value; any other value, including one that starts with <c>-</c>, is accepted.
    /// </remarks>
    /// <exception cref="ArgumentException">
    ///     Thrown when no value is available at <paramref name="index"/>, or the token there is one of
    ///     the tool's own option names. The exception has no parameter name, so its message is exactly
    ///     <c>"{arg} requires {description}"</c>, as <c>Program</c> prints it.
    /// </exception>
    public static string GetRequiredStringArgument(
        string arg,
        IReadOnlyList<string> args,
        ref int index,
        string description)
    {
        // A missing value, or another option of the tool in its place, is a missing value
        if (index >= args.Count || KnownOptions.Contains(args[index]))
        {
            // No parameter name: Program prints the message, which must not end in "(Parameter 'args')"
            throw new ArgumentException($"{arg} requires {description}");
        }

        return args[index++];
    }

    /// <summary>
    ///     Gets a required integer argument value in the range [<paramref name="min"/>, <paramref name="max"/>],
    ///     advancing <paramref name="index"/> past it.
    /// </summary>
    /// <param name="arg">The flag token that requires the value (used in error messages).</param>
    /// <param name="args">All arguments in the current parsing scope.</param>
    /// <param name="index">
    ///     The index of the value to read; advanced by one on success.
    /// </param>
    /// <param name="description">Description of what's required, used in error messages.</param>
    /// <param name="min">Minimum valid value (inclusive).</param>
    /// <param name="max">Maximum valid value (inclusive).</param>
    /// <returns>The argument value as an integer in [<paramref name="min"/>, <paramref name="max"/>].</returns>
    /// <exception cref="ArgumentException">
    ///     Thrown when no value is available at <paramref name="index"/>, the token there is one of the
    ///     tool's own option names, or the value is not an integer within range. The exception has no
    ///     parameter name.
    /// </exception>
    public static int GetRequiredIntArgument(
        string arg,
        IReadOnlyList<string> args,
        ref int index,
        string description,
        int min = 1,
        int max = int.MaxValue)
    {
        var value = GetRequiredStringArgument(arg, args, ref index, description);
        if (!int.TryParse(value, out var result) || result < min || result > max)
        {
            throw new ArgumentException($"{arg} requires an integer between {min} and {max} for {description}");
        }

        return result;
    }
}
