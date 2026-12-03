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

using DemaConsulting.SysML2Tools.Cli;
using DemaConsulting.SysML2Tools.Query;

namespace DemaConsulting.SysML2Tools.Tests;

/// <summary>
///     Unit tests for the Context class.
/// </summary>
[Collection("Sequential")]
public class ContextTests
{
    /// <summary>
    ///     Test creating a context with no arguments.
    /// </summary>
    [Fact]
    public void Context_Create_NoArguments_ReturnsDefaultContext()
    {
        // Act: execute the operation being tested
        using var context = Context.Create([]);

        // Assert: verify expected behavior
        Assert.False(context.Version);
        Assert.False(context.Help);
        Assert.False(context.Silent);
        Assert.False(context.Validate);
        Assert.Null(context.ResultsFile);
        Assert.Equal(1, context.HeadingDepth);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the version flag.
    /// </summary>
    [Fact]
    public void Context_Create_VersionFlag_SetsVersionTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--version"]);

        // Assert: verify expected behavior
        Assert.True(context.Version);
        Assert.False(context.Help);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the short version flag.
    /// </summary>
    [Fact]
    public void Context_Create_ShortVersionFlag_SetsVersionTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["-v"]);

        // Assert: verify expected behavior
        Assert.True(context.Version);
        Assert.False(context.Help);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the help flag.
    /// </summary>
    [Fact]
    public void Context_Create_HelpFlag_SetsHelpTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--help"]);

        // Assert: verify expected behavior
        Assert.False(context.Version);
        Assert.True(context.Help);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the short help flag -h.
    /// </summary>
    [Fact]
    public void Context_Create_ShortHelpFlag_H_SetsHelpTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["-h"]);

        // Assert: verify expected behavior
        Assert.False(context.Version);
        Assert.True(context.Help);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the short help flag -?.
    /// </summary>
    [Fact]
    public void Context_Create_ShortHelpFlag_Question_SetsHelpTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["-?"]);

        // Assert: verify expected behavior
        Assert.False(context.Version);
        Assert.True(context.Help);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the silent flag.
    /// </summary>
    [Fact]
    public void Context_Create_SilentFlag_SetsSilentTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--silent"]);

        // Assert: verify expected behavior
        Assert.True(context.Silent);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the validate flag.
    /// </summary>
    [Fact]
    public void Context_Create_ValidateFlag_SetsValidateTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--validate"]);

        // Assert: verify expected behavior
        Assert.True(context.Validate);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the results flag.
    /// </summary>
    [Fact]
    public void Context_Create_ResultsFlag_SetsResultsFile()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--results", "test.trx"]);

        // Assert: verify expected behavior
        Assert.Equal("test.trx", context.ResultsFile);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the log flag.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_OpensLogFile()
    {
        // Arrange: setup test conditions
        var logFile = Path.GetTempFileName();
        try
        {
            // Act: execute the operation being tested
            using (var context = Context.Create(["--log", logFile]))
            {
                context.WriteLine("Test message");
                Assert.Equal(0, context.ExitCode);
            }

            // Assert: verify expected behavior
            // Verify log file was written
            Assert.True(File.Exists(logFile));
            var logContent = File.ReadAllText(logFile);
            Assert.Contains("Test message", logContent);
        }
        finally
        {
            if (File.Exists(logFile))
            {
                File.Delete(logFile);
            }
        }
    }

    /// <summary>
    ///     Test creating a context with an unknown argument throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_UnknownArgument_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["--unknown"]));
        Assert.Contains("Unsupported argument", exception.Message);
    }

    /// <summary>
    ///     Test that an argument error message is exactly the intended text, with no parameter-name suffix.
    /// </summary>
    [Fact]
    public void Context_Create_UnknownArgument_MessageHasNoParameterName()
    {
        // Act: parse an unknown argument
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["--unknown"]));

        // Assert: the message is the intended text only, as Program prints it to the user
        Assert.Equal("Unsupported argument '--unknown'", exception.Message);
    }

    /// <summary>
    ///     Test that every command's argument errors carry no parameter-name suffix.
    /// </summary>
    [Fact]
    public void Context_Create_CommandArgumentErrors_MessagesHaveNoParameterName()
    {
        // Arrange: one invalid invocation of each command parser and of the shared value helpers
        string[][] invocations =
        [
            ["lint", "--auto"],
            ["render", "--kind"],
            ["export", "--view"],
            ["query", "list", "--auto"],
            ["query", "bogus"],
            ["query", "impact", "--walk-depth", "zero"],
            ["--depth", "abc"]
        ];

        // Act & Assert: every message is free of the "(Parameter '...')" suffix
        Assert.All(invocations, args =>
        {
            var exception = Assert.Throws<ArgumentException>(() => Context.Create(args));
            Assert.DoesNotContain("(Parameter", exception.Message);
            Assert.Null(exception.ParamName);
        });
    }

    /// <summary>
    ///     Test that an option of the tool given in place of the --log value is reported as a missing value.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_FollowedByOption_ThrowsArgumentException()
    {
        // Act: give another option of the tool where the log file name belongs
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["--log", "--silent"]));

        // Assert: the usual missing-value error is reported instead of taking '--silent' as the file name
        Assert.Equal("--log requires a filename argument", exception.Message);
    }

    /// <summary>
    ///     Test that an option of the tool given in place of the --results value is reported as a missing value.
    /// </summary>
    [Fact]
    public void Context_Create_ResultsFlag_FollowedByOption_ThrowsArgumentException()
    {
        // Act: give another option of the tool where the results file name belongs
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["--results", "--validate"]));

        // Assert: the usual missing-value error is reported
        Assert.Equal("--results requires a results filename argument", exception.Message);
    }

    /// <summary>
    ///     Test that a command-scoped option given in place of the --log value is reported as a missing value.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_FollowedByCommandOption_ThrowsArgumentException()
    {
        // Act: give an option of the render command where the log file name belongs
        var exception = Assert.Throws<ArgumentException>(
            () => Context.Create(["render", "--log", "--auto", "model.sysml"]));

        // Assert: the usual missing-value error is reported
        Assert.Equal("--log requires a filename argument", exception.Message);
    }

    /// <summary>
    ///     Test that a value starting with '-' that is not an option of the tool is still accepted.
    /// </summary>
    [Fact]
    public void Context_Create_ResultsFlag_DashPrefixedValue_SetsResultsFile()
    {
        // Act: give a file name that starts with '-' but is not an option name
        using var context = Context.Create(["--results", "-results.trx"]);

        // Assert: the value is taken as the file name
        Assert.Equal("-results.trx", context.ResultsFile);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with --log flag but no value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_WithoutValue_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["--log"]));
        Assert.Contains("--log", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with --results flag but no value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_ResultsFlag_WithoutValue_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["--results"]));
        Assert.Contains("--results", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with the --result alias flag (legacy alias for --results).
    /// </summary>
    [Fact]
    public void Context_Create_ResultAliasFlag_SetsResultsFile()
    {
        // Act: execute the operation using the legacy --result alias
        using var context = Context.Create(["--result", "test.trx"]);

        // Assert: verify --result sets ResultsFile identically to --results
        Assert.Equal("test.trx", context.ResultsFile);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with --result flag but no value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_ResultAliasFlag_WithoutValue_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["--result"]));
        Assert.Contains("--result", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with the depth flag.
    /// </summary>
    [Fact]
    public void Context_Create_DepthFlag_SetsHeadingDepth()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--depth", "3"]);

        // Assert: verify expected behavior
        Assert.Equal(3, context.HeadingDepth);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with no depth flag returns default heading depth of 1.
    /// </summary>
    [Fact]
    public void Context_Create_NoDepthFlag_ReturnsDefaultHeadingDepth()
    {
        // Act: execute the operation being tested
        using var context = Context.Create([]);

        // Assert: verify default depth is 1
        Assert.Equal(1, context.HeadingDepth);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with --depth flag but no value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_DepthFlag_WithoutValue_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["--depth"]));
        Assert.Contains("--depth", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with --depth flag and non-integer value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_DepthFlag_NonIntegerValue_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["--depth", "abc"]));
        Assert.Contains("--depth", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with --depth flag and zero value throws exception.
    /// </summary>
    [Fact]
    public void Context_Create_DepthFlag_ZeroValue_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["--depth", "0"]));
        Assert.Contains("--depth", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with --depth flag and value exceeding maximum (6) does not throw;
    ///     it clamps HeadingDepth to 6.
    /// </summary>
    [Fact]
    public void Context_Create_DepthFlag_ExceedsMaxValue_ClampsHeadingDepth()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["--depth", "7"]);

        // Assert: HeadingDepth is clamped to 6
        Assert.Equal(6, context.HeadingDepth);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the --view flag sets the ViewName property.
    /// </summary>
    [Fact]
    public void Context_Create_ViewFlag_SetsViewName()
    {
        // Act: execute the operation being tested — --view is scoped to the render command
        using var context = Context.Create(["render", "--view", "MyView"]);

        // Assert: verify expected behavior
        Assert.Equal("MyView", context.Render!.ViewName);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test WriteLine writes to console output when not silent.
    /// </summary>
    [Fact]
    public void Context_WriteLine_NotSilent_WritesToConsole()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create([]);

            // Act: execute the operation being tested
            context.WriteLine("Test message");

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.Contains("Test message", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test WriteLine does not write to console when silent.
    /// </summary>
    [Fact]
    public void Context_WriteLine_Silent_DoesNotWriteToConsole()
    {
        // Arrange: setup test conditions
        var originalOut = Console.Out;
        try
        {
            using var outWriter = new StringWriter();
            Console.SetOut(outWriter);
            using var context = Context.Create(["--silent"]);

            // Act: execute the operation being tested
            context.WriteLine("Test message");

            // Assert: verify expected behavior
            var output = outWriter.ToString();
            Assert.DoesNotContain("Test message", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    /// <summary>
    ///     Test WriteError does not write to console when silent.
    /// </summary>
    [Fact]
    public void Context_WriteError_Silent_DoesNotWriteToConsole()
    {
        // Arrange: setup test conditions
        var originalError = Console.Error;
        try
        {
            using var errWriter = new StringWriter();
            Console.SetError(errWriter);
            using var context = Context.Create(["--silent"]);

            // Act: execute the operation being tested
            context.WriteError("Test error message");

            // Assert - error output should be suppressed in silent mode
            var output = errWriter.ToString();
            Assert.DoesNotContain("Test error message", output);
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    /// <summary>
    ///     Test WriteError sets exit code to 1.
    /// </summary>
    [Fact]
    public void Context_WriteError_SetsErrorExitCode()
    {
        // Arrange: setup test conditions
        var originalError = Console.Error;
        try
        {
            using var errWriter = new StringWriter();
            Console.SetError(errWriter);
            using var context = Context.Create([]);

            // Act: execute the operation being tested
            context.WriteError("Test error message");

            // Assert: verify expected behavior
            Assert.Equal(1, context.ExitCode);
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    /// <summary>
    ///     Test WriteError writes message to console when not silent.
    /// </summary>
    [Fact]
    public void Context_WriteError_NotSilent_WritesToConsole()
    {
        // Arrange: setup test conditions
        var originalError = Console.Error;
        try
        {
            using var errWriter = new StringWriter();
            Console.SetError(errWriter);
            using var context = Context.Create([]);

            // Act: execute the operation being tested
            context.WriteError("Test error message");

            // Assert: verify expected behavior
            var output = errWriter.ToString();
            Assert.Contains("Test error message", output);
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    /// <summary>
    ///     Test WriteError writes message to log file when logging is enabled.
    /// </summary>
    [Fact]
    public void Context_WriteError_WritesToLogFile()
    {
        // Arrange: setup test conditions
        var logFile = Path.GetTempFileName();
        try
        {
            // Act - use silent to avoid console output; verify the error still goes to the log
            using (var context = Context.Create(["--silent", "--log", logFile]))
            {
                context.WriteError("Test error in log");
                Assert.Equal(1, context.ExitCode);
            }

            // Assert - log file should contain the error message
            Assert.True(File.Exists(logFile));
            var logContent = File.ReadAllText(logFile);
            Assert.Contains("Test error in log", logContent);
        }
        finally
        {
            if (File.Exists(logFile))
            {
                File.Delete(logFile);
            }
        }
    }

    /// <summary>
    ///     Test creating a context with --log flag pointing to an invalid path throws InvalidOperationException.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_InvalidPath_ThrowsInvalidOperationException()
    {
        // Arrange: a path that cannot be opened as a file (directory or invalid characters)
        // Use a directory path so it cannot be opened as a file
        var invalidLogPath = Path.GetTempPath(); // temp directory itself, not a file

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => Context.Create(["--log", invalidLogPath]));
    }

    /// <summary>
    ///     Test that --log creates the folder of the log file when it does not exist.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_MissingFolder_CreatesLogFile()
    {
        // Arrange: a log file path below a folder that does not exist
        var rootDir = Path.Combine(Path.GetTempPath(), $"context_test_{Guid.NewGuid()}");
        var logFile = Path.Combine(rootDir, "missing", "output.log");
        try
        {
            // Act: open the log and write to it
            using (var context = Context.Create(["--silent", "--log", logFile]))
            {
                context.WriteLine("Test message");
            }

            // Assert: the folder and the log file were created
            Assert.Contains("Test message", File.ReadAllText(logFile));
        }
        finally
        {
            if (Directory.Exists(rootDir))
            {
                Directory.Delete(rootDir, true);
            }
        }
    }

    /// <summary>
    ///     Test that --log reports an InvalidOperationException when the folder of the log file cannot be created.
    /// </summary>
    [Fact]
    public void Context_Create_LogFlag_FolderCannotBeCreated_ThrowsInvalidOperationException()
    {
        // Arrange: a file that stands where a folder of the log file must be
        var blockingFile = Path.Combine(Path.GetTempPath(), $"context_test_{Guid.NewGuid()}.txt");
        File.WriteAllText(blockingFile, "not a folder");
        try
        {
            // Act & Assert: the usual log-open error is reported
            var exception = Assert.Throws<InvalidOperationException>(() =>
                Context.Create(["--log", Path.Combine(blockingFile, "sub", "output.log")]));
            Assert.StartsWith("Failed to open log file", exception.Message);
        }
        finally
        {
            File.Delete(blockingFile);
        }
    }

    /// <summary>
    ///     Test creating a context with the render command sets Command to SysmlCommand.Render.
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_SetsCommandRender()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["render"]);

        // Assert: verify expected behavior
        Assert.Equal(SysmlCommand.Render, context.Command);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with render command and --format svg sets Render.Format to "svg".
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_WithFormat_SetsSvgFormat()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["render", "--format", "svg"]);

        // Assert: verify expected behavior
        Assert.Equal("svg", context.Render!.Format);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with render command and --format png sets Render.Format to "png".
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_WithPngFormat_SetsPngFormat()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["render", "--format", "png"]);

        // Assert: verify expected behavior
        Assert.Equal("png", context.Render!.Format);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with render command and --output sets OutputDirectory.
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_WithOutput_SetsOutputDirectory()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["render", "--output", "output/path"]);

        // Assert: verify expected behavior
        Assert.Equal("output/path", context.Render!.OutputDirectory);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with render command and a file pattern sets Files.
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_WithFiles_SetsFiles()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["render", "*.sysml"]);

        // Assert: verify expected behavior
        Assert.Single(context.Render!.Files);
        Assert.Equal("*.sysml", context.Render.Files[0]);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with render --format but no value throws ArgumentException.
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_FormatWithoutValue_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["render", "--format"]));
        Assert.Contains("--format", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with render --output but no value throws ArgumentException.
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_OutputWithoutValue_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["render", "--output"]));
        Assert.Contains("--output", exception.Message);
    }

    /// <summary>
    ///     Test that a render option given in place of the --view value is reported as a missing value.
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_ViewFollowedByOption_ThrowsArgumentException()
    {
        // Act: give the --auto option where the view name belongs
        var exception = Assert.Throws<ArgumentException>(
            () => Context.Create(["render", "--view", "--auto", "model.sysml"]));

        // Assert: the usual missing-value error is reported instead of a view named '--auto'
        Assert.Equal("--view requires a view name argument", exception.Message);
    }

    /// <summary>
    ///     Test that a render value starting with '-' that is not an option of the tool is still accepted.
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_DashPrefixedValue_SetsOutputDirectory()
    {
        // Act: give an output folder name that starts with '-' but is not an option name
        using var context = Context.Create(["render", "--output", "-diagrams", "model.sysml"]);

        // Assert: the value is taken as the output folder
        Assert.Equal("-diagrams", context.Render!.OutputDirectory);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the export command sets Command to SysmlCommand.Export.
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_SetsCommandExport()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["export"]);

        // Assert: verify expected behavior
        Assert.Equal(SysmlCommand.Export, context.Command);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with export command and --format jsonl sets Export.Format to "jsonl".
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_WithFormat_SetsFormat()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["export", "--format", "jsonl"]);

        // Assert: verify expected behavior
        Assert.Equal("jsonl", context.Export!.Format);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with export command and --output sets Export.Output.
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_WithOutput_SetsOutput()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["export", "--output", "out.json"]);

        // Assert: verify expected behavior
        Assert.Equal("out.json", context.Export!.Output);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with export command and --include-stdlib sets Export.IncludeStdlib to true.
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_WithIncludeStdlibFlag_SetsIncludeStdlibTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["export", "--include-stdlib"]);

        // Assert: verify expected behavior
        Assert.True(context.Export!.IncludeStdlib);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with export command and --target sets Export.Target.
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_WithTarget_SetsTarget()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["export", "--target", "Model::Vehicle"]);

        // Assert: verify expected behavior
        Assert.Equal("Model::Vehicle", context.Export!.Target);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with export command and --filter sets Export.FilterExpression.
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_WithFilter_SetsFilterExpression()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["export", "--filter", "@Critical"]);

        // Assert: verify expected behavior
        Assert.Equal("@Critical", context.Export!.FilterExpression);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with export command and a file pattern sets Files.
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_WithFiles_SetsFiles()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["export", "*.sysml"]);

        // Assert: verify expected behavior
        Assert.Single(context.Export!.Files);
        Assert.Equal("*.sysml", context.Export.Files[0]);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with export --format but no value throws ArgumentException.
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_FormatWithoutValue_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["export", "--format"]));
        Assert.Contains("--format", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with export --output but no value throws ArgumentException.
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_OutputWithoutValue_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["export", "--output"]));
        Assert.Contains("--output", exception.Message);
    }

    /// <summary>
    ///     Test that an export option given in place of the --output value is reported as a missing value.
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_OutputFollowedByOption_ThrowsArgumentException()
    {
        // Act: give the --include-stdlib option where the output file name belongs
        var exception = Assert.Throws<ArgumentException>(
            () => Context.Create(["export", "--output", "--include-stdlib", "model.sysml"]));

        // Assert: the usual missing-value error is reported instead of a file named '--include-stdlib'
        Assert.Equal("--output requires an output file path argument", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with the query command and each of the 12 verb tokens sets
    ///     Command to SysmlCommand.Query and Query.Verb to the matching enum value.
    /// </summary>
    [Theory]
    [InlineData("uses")]
    [InlineData("used-by")]
    [InlineData("dependencies")]
    [InlineData("impact")]
    [InlineData("describe")]
    [InlineData("hierarchy")]
    [InlineData("requirements")]
    [InlineData("interface")]
    [InlineData("connections")]
    [InlineData("states")]
    [InlineData("list")]
    [InlineData("find")]
    public void Context_Create_QueryCommand_WithVerbToken_SetsQueryVerb(string token)
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", token, "--element", "Pkg::Foo"]);

        // Assert: verify expected behavior
        Assert.Equal(SysmlCommand.Query, context.Command);
        Assert.NotNull(context.Query);
        Assert.Equal(token, QueryVerbParsing.ToToken(context.Query.Verb));
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the query command and an unknown verb throws
    ///     ArgumentException naming the bad token.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_UnknownVerb_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["query", "bogus"]));
        Assert.Contains("bogus", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with the query command, no verb, and --help leaves Query null.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_NoVerbWithHelp_LeavesQueryNull()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "--help"]);

        // Assert: verify expected behavior
        Assert.Equal(SysmlCommand.Query, context.Command);
        Assert.True(context.Help);
        Assert.Null(context.Query);
    }

    /// <summary>
    ///     Test creating a context with the query command and --element sets Query.Element.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithElementFlag_SetsElement()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "uses", "--element", "Pkg::Foo"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Equal("Pkg::Foo", context.Query.Element);
    }

    /// <summary>
    ///     Test creating a context with the query command and -e (short flag) sets Query.Element.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithShortElementFlag_SetsElement()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "uses", "-e", "Pkg::Foo"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Equal("Pkg::Foo", context.Query.Element);
    }

    /// <summary>
    ///     Test creating a context with the query command and --direction sets Query.Direction.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithDirectionFlag_SetsDirection()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "hierarchy", "--element", "Pkg::Foo", "--direction", "up"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Equal("up", context.Query.Direction);
    }

    /// <summary>
    ///     Test creating a context with the query command and --kind sets Query.Kind.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithKindFlag_SetsKind()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "list", "--kind", "part"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Equal("part", context.Query.Kind);
    }

    /// <summary>
    ///     Test creating a context with the query command and --name sets Query.NameFilter.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithNameFlag_SetsNameFilter()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "find", "--name", "Engine"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Equal("Engine", context.Query.NameFilter);
    }

    /// <summary>
    ///     Test creating a context with the query command and --include-stdlib sets
    ///     Query.IncludeStdlib to true.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithIncludeStdlibFlag_SetsIncludeStdlibTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "list", "--include-stdlib"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.True(context.Query.IncludeStdlib);
    }

    /// <summary>
    ///     Test creating a context with the query command and --include-connections sets
    ///     Query.IncludeConnections to true, proving the Tool CLI forwards the flag to Core's
    ///     parser without any Tool-side parsing of its own.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithIncludeConnectionsFlag_SetsIncludeConnectionsTrue()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "impact", "--include-connections"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.True(context.Query.IncludeConnections);
    }

    /// <summary>
    ///     Test creating a context with the query command and --format markdown sets
    ///     Query.Format independently of the render command's --format (context.Render is null
    ///     for a query invocation, so there is no shared field to disturb).
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithFormatMarkdown_SetsQueryFormat()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "list", "--format", "markdown"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Equal("markdown", context.Query.Format);
        Assert.Null(context.Render);
    }

    /// <summary>
    ///     Test creating a context with the query command and --format json sets Query.Format.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithFormatJson_SetsQueryFormat()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "list", "--format", "json"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Equal("json", context.Query.Format);
    }

    /// <summary>
    ///     Test creating a context with the query command and --walk-depth sets Query.WalkDepth
    ///     without affecting the global --depth/HeadingDepth flow.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithWalkDepthFlag_SetsQueryWalkDepth()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "impact", "--element", "Pkg::Foo", "--walk-depth", "3"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Equal(3, context.Query.WalkDepth);
        Assert.Equal(1, context.HeadingDepth);
    }

    /// <summary>
    ///     Test creating a context with the query command and no --heading leaves the property
    ///     null (default behavior unchanged).
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithoutHeading_LeavesHeadingNull()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "list"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Null(context.Query.Heading);
    }

    /// <summary>
    ///     Test creating a context with the query command and --heading sets Query.Heading.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithHeadingFlag_SetsHeading()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "list", "--heading", "Custom Heading"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Equal("Custom Heading", context.Query.Heading);
    }

    /// <summary>
    ///     Test creating a context with the query command and file globs after the verb sets
    ///     Context.QueryFiles, leaving the lint/render option objects null.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithFiles_SetsQueryFilesNotTopLevelFiles()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "list", "*.sysml"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Single(context.QueryFiles);
        Assert.Equal("*.sysml", context.QueryFiles[0]);
        Assert.Null(context.Lint);
        Assert.Null(context.Render);
    }

    /// <summary>
    ///     Test creating a context with the query command and --output sets Context.QueryOutput.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithOutputFlag_SetsQueryOutput()
    {
        // Act: execute the operation being tested
        using var context = Context.Create(["query", "list", "--output", "output/path.md"]);

        // Assert: verify expected behavior
        Assert.NotNull(context.Query);
        Assert.Equal("output/path.md", context.QueryOutput);
        Assert.False(context.QueryStrictUnresolved);
    }

    /// <summary>
    ///     Test that <c>--strict-unresolved</c> is parsed for the lint command.
    /// </summary>
    [Fact]
    public void Context_Create_LintCommand_WithStrictUnresolved_SetsStrictUnresolved()
    {
        // Act
        using var context = Context.Create(["lint", "--strict-unresolved", "a.sysml"]);

        // Assert
        Assert.NotNull(context.Lint);
        Assert.True(context.Lint.StrictUnresolved);
        Assert.Equal(["a.sysml"], context.Lint.Files);
    }

    /// <summary>
    ///     Test that lint defaults to warnings for unresolved references (flag not set).
    /// </summary>
    [Fact]
    public void Context_Create_LintCommand_WithoutStrictUnresolved_DefaultsFalse()
    {
        // Act
        using var context = Context.Create(["lint", "a.sysml"]);

        // Assert
        Assert.NotNull(context.Lint);
        Assert.False(context.Lint.StrictUnresolved);
    }

    /// <summary>
    ///     Test that <c>--strict-unresolved</c> is parsed for the render command.
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_WithStrictUnresolved_SetsStrictUnresolved()
    {
        // Act
        using var context = Context.Create(["render", "--strict-unresolved", "a.sysml"]);

        // Assert
        Assert.NotNull(context.Render);
        Assert.True(context.Render.StrictUnresolved);
        Assert.Equal(["a.sysml"], context.Render.Files);
    }

    /// <summary>
    ///     Test that render defaults to warnings for unresolved references (flag not set).
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_WithoutStrictUnresolved_DefaultsFalse()
    {
        // Act
        using var context = Context.Create(["render", "a.sysml"]);

        // Assert
        Assert.NotNull(context.Render);
        Assert.False(context.Render.StrictUnresolved);
    }

    /// <summary>
    ///     Test that <c>--strict-unresolved</c> is parsed for the export command.
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_WithStrictUnresolved_SetsStrictUnresolved()
    {
        // Act
        using var context = Context.Create(["export", "--strict-unresolved", "a.sysml"]);

        // Assert
        Assert.NotNull(context.Export);
        Assert.True(context.Export.StrictUnresolved);
        Assert.Equal(["a.sysml"], context.Export.Files);
    }

    /// <summary>
    ///     Test that export defaults to warnings for unresolved references (flag not set).
    /// </summary>
    [Fact]
    public void Context_Create_ExportCommand_WithoutStrictUnresolved_DefaultsFalse()
    {
        // Act
        using var context = Context.Create(["export", "a.sysml"]);

        // Assert
        Assert.NotNull(context.Export);
        Assert.False(context.Export.StrictUnresolved);
    }

    /// <summary>
    ///     Test that the query command's <c>--strict-unresolved</c> pre-scan sets
    ///     <see cref="Context.QueryStrictUnresolved"/> and leaves the remaining tokens to Core's parser.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithStrictUnresolved_SetsQueryStrictUnresolved()
    {
        // Act
        using var context = Context.Create(["query", "list", "--strict-unresolved", "a.sysml"]);

        // Assert
        Assert.NotNull(context.Query);
        Assert.True(context.QueryStrictUnresolved);
        Assert.Equal(["a.sysml"], context.QueryFiles);
    }

    /// <summary>
    ///     Test that query defaults to warnings for unresolved references (flag not set).
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_WithoutStrictUnresolved_DefaultsFalse()
    {
        // Act
        using var context = Context.Create(["query", "list", "a.sysml"]);

        // Assert
        Assert.NotNull(context.Query);
        Assert.False(context.QueryStrictUnresolved);
    }

    /// <summary>
    ///     Test that the removed <c>--warn-unresolved</c> option is rejected as unsupported by
    ///     the lint, render, export and query commands.
    /// </summary>
    [Theory]
    [InlineData("lint")]
    [InlineData("render")]
    [InlineData("export")]
    [InlineData("query")]
    public void Context_Create_WarnUnresolvedFlag_ThrowsArgumentException(string command)
    {
        // Arrange
        string[] args = command == "query"
            ? ["query", "list", "--warn-unresolved", "a.sysml"]
            : [command, "--warn-unresolved", "a.sysml"];

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(args));
        Assert.Contains("--warn-unresolved", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with query --output but no value throws ArgumentException.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_OutputWithoutValue_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => Context.Create(["query", "list", "--output"]));
        Assert.Contains("--output", exception.Message);
    }

    /// <summary>
    ///     Test that a query option given in place of the --output value is reported as a missing value.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_OutputFollowedByOption_ThrowsArgumentException()
    {
        // Act: give the --include-stdlib option where the output file name belongs
        var exception = Assert.Throws<ArgumentException>(
            () => Context.Create(["query", "list", "--output", "--include-stdlib", "model.sysml"]));

        // Assert: the usual missing-value error is reported
        Assert.Equal("--output requires an output file path argument", exception.Message);
    }

    /// <summary>
    ///     Test that a query option given in place of the --name value is reported as a missing value.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_NameFollowedByOption_ThrowsArgumentException()
    {
        // Act: give the --kind option where the name filter belongs
        var exception = Assert.Throws<ArgumentException>(
            () => Context.Create(["query", "find", "--name", "--kind", "part", "model.sysml"]));

        // Assert: the usual missing-value error is reported instead of a name filter of '--kind'
        Assert.Equal("--name requires a name filter argument", exception.Message);
    }

    /// <summary>
    ///     Test that a query value starting with '-' that is not an option of the tool is still accepted.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_DashPrefixedValue_SetsNameFilter()
    {
        // Act: give a name filter that starts with '-' but is not an option name
        using var context = Context.Create(["query", "find", "--name", "-Sensor", "model.sysml"]);

        // Assert: the value is taken as the name filter
        Assert.Equal("-Sensor", context.Query!.NameFilter);
        Assert.Equal(0, context.ExitCode);
    }

    /// <summary>
    ///     Test creating a context with the lint command and an out-of-scope flag (--auto,
    ///     belonging to render) throws ArgumentException naming the flag and the 'lint' command.
    /// </summary>
    [Fact]
    public void Context_Create_LintCommand_OutOfScopeAutoFlag_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => Context.Create(["lint", "--auto", "file.sysml"]));
        Assert.Contains("--auto", exception.Message);
        Assert.Contains("lint", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with the lint command and an out-of-scope flag (--kind,
    ///     belonging to query) throws ArgumentException naming the flag and the 'lint' command.
    /// </summary>
    [Fact]
    public void Context_Create_LintCommand_OutOfScopeKindFlag_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => Context.Create(["lint", "--kind", "part", "file.sysml"]));
        Assert.Contains("--kind", exception.Message);
        Assert.Contains("lint", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with the render command and an out-of-scope flag (--kind,
    ///     belonging to query) throws ArgumentException naming the flag and the 'render' command.
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_OutOfScopeKindFlag_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => Context.Create(["render", "--kind", "foo", "file.sysml"]));
        Assert.Contains("--kind", exception.Message);
        Assert.Contains("render", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with the render command and an out-of-scope flag (--element,
    ///     belonging to query) throws ArgumentException naming the flag and the 'render' command.
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_OutOfScopeElementFlag_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => Context.Create(["render", "--element", "Pkg::Foo", "file.sysml"]));
        Assert.Contains("--element", exception.Message);
        Assert.Contains("render", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with the query command and an out-of-scope flag (--auto,
    ///     belonging to render) throws ArgumentException naming the flag and the 'query' command.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_OutOfScopeAutoFlag_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => Context.Create(["query", "describe", "--auto", "file.sysml"]));
        Assert.Contains("--auto", exception.Message);
        Assert.Contains("query", exception.Message);
    }

    /// <summary>
    ///     Test creating a context with the query command and no verb token (and no --help)
    ///     throws a clear ArgumentException rather than silently leaving Query null.
    /// </summary>
    [Fact]
    public void Context_Create_QueryCommand_NoVerbNoHelp_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => Context.Create(["query"]));
        Assert.Contains("verb", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    ///     Test creating a context with the render command and --format but an unsupported value
    ///     does not throw at parse time; validation is deferred to RenderCommand.RunAsync.
    /// </summary>
    [Fact]
    public void Context_Create_RenderCommand_WithUnsupportedFormatValue_DoesNotThrowAtParseTime()
    {
        // Act: execute the operation being tested — value validation happens later, in RunAsync
        using var context = Context.Create(["render", "--format", "xml", "file.sysml"]);

        // Assert: the raw value is captured without eager validation
        Assert.Equal("xml", context.Render!.Format);
    }
}


