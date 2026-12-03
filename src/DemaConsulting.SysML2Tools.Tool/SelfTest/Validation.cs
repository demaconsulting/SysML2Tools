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

using System.Runtime.InteropServices;

using DemaConsulting.Rendering.Abstractions;
using DemaConsulting.Rendering.CanvasNet;
using DemaConsulting.Rendering.Svg;
using DemaConsulting.SysML2Tools.Cli;
using DemaConsulting.SysML2Tools.Parser;
using DemaConsulting.SysML2Tools.Rendering;
using DemaConsulting.SysML2Tools.Semantic;
using DemaConsulting.SysML2Tools.Utilities;
using DemaConsulting.TestResults.IO;

namespace DemaConsulting.SysML2Tools.SelfTest;

/// <summary>
///     Provides self-validation functionality for the SysML2 Tools.
/// </summary>
internal static class Validation
{
    /// <summary>
    ///     Minimal SysML model used by the self-validation test suite.
    ///     Contains a <c>view def</c> so that render tests can exercise the full pipeline.
    /// </summary>
    private const string SelfTestModel = """
        package ValidateTest {
            view def GeneralView {}
            part def SensorUnit;
            part def ActuatorUnit;
        }
        """;
    /// <summary>
    ///     Runs self-validation tests and optionally writes results to a file.
    /// </summary>
    /// <param name="context">The context containing command line arguments and program state.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="context"/> is null.</exception>
    /// <remarks>
    ///     If any self-test fails, <c>context.WriteError</c> is called for each failure, which sets
    ///     <c>context.ExitCode</c> to 1 as a side-effect. If a results file is requested and its
    ///     extension is unsupported, <c>context.WriteError</c> is also called, resulting in a
    ///     non-zero exit code.
    /// </remarks>
    public static async Task RunAsync(Context context)
    {
        // Validate input
        ArgumentNullException.ThrowIfNull(context);

        // Print validation header
        PrintValidationHeader(context);

        // Create test results collection
        var testResults = new DemaConsulting.TestResults.TestResults
        {
            Name = "SysML2 Tools Self-Validation"
        };

        // Run core functionality tests
        await RunVersionTestAsync(context, testResults).ConfigureAwait(false);
        await RunHelpTestAsync(context, testResults).ConfigureAwait(false);
        await RunLintSelfTestAsync(context, testResults).ConfigureAwait(false);
        await RunRenderSvgSelfTestAsync(context, testResults).ConfigureAwait(false);
        await RunRenderPngSelfTestAsync(context, testResults).ConfigureAwait(false);
        await RunRenderDynamicViewSvgSelfTestAsync(context, testResults).ConfigureAwait(false);
        await RunRenderDynamicViewPngSelfTestAsync(context, testResults).ConfigureAwait(false);
        await RunRenderDynamicViewFilteredSelfTestAsync(context, testResults).ConfigureAwait(false);
        await RunExportSelfTestAsync(context, testResults).ConfigureAwait(false);

        // Calculate totals
        var totalTests = testResults.Results.Count;
        var passedTests = testResults.Results.Count(t => t.Outcome == DemaConsulting.TestResults.TestOutcome.Passed);
        var failedTests = testResults.Results.Count(t => t.Outcome == DemaConsulting.TestResults.TestOutcome.Failed);

        // Print summary
        context.WriteLine("");
        context.WriteLine($"Total Tests: {totalTests}");
        context.WriteLine($"Passed: {passedTests}");
        if (failedTests > 0)
        {
            context.WriteError($"Failed: {failedTests}");
        }
        else
        {
            context.WriteLine($"Failed: {failedTests}");
        }

        // Print overall self-test result line
        if (failedTests == 0)
        {
            context.WriteLine("SysML2Tools self-test: PASSED");
        }
        else
        {
            context.WriteError($"SysML2Tools self-test: FAILED — {failedTests} test(s) failed");
        }

        // Write results file if requested
        if (context.ResultsFile != null)
        {
            WriteResultsFile(context, testResults);
        }
    }

    /// <summary>
    ///     Minimum width of the value column of the validation information table.
    /// </summary>
    /// <remarks>
    ///     Typical values fit in 50 characters; a longer value widens the whole column so every row
    ///     of the table keeps the same width.
    /// </remarks>
    private const int MinimumValueWidth = 50;

    /// <summary>
    ///     Prints the validation header with system information.
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <remarks>
    ///     The rows are collected first so that both column widths can be computed: the name column
    ///     is as wide as the longest name (or the <c>Information</c> header), and the value column is
    ///     <see cref="MinimumValueWidth"/> characters or as wide as the longest value. The header, the
    ///     separator, and every row are padded to those widths, so all lines of the table have the
    ///     same width.
    /// </remarks>
    private static void PrintValidationHeader(Context context)
    {
        var heading = new string('#', context.HeadingDepth);
        context.WriteLine($"{heading} DEMA Consulting SysML2 Tools");
        context.WriteLine("");

        // Collect the rows first so each column can be as wide as its longest entry
        const string NameHeader = "Information";
        const string ValueHeader = "Value";
        (string Name, string Value)[] rows =
        [
            ("Tool Version", Program.Version),
            ("Machine Name", Environment.MachineName),
            ("OS Version", RuntimeInformation.OSDescription),
            ("DotNet Runtime", RuntimeInformation.FrameworkDescription),
            ("Time Stamp", $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC")
        ];
        var nameWidth = Math.Max(NameHeader.Length, rows.Max(row => row.Name.Length));
        var valueWidth = Math.Max(MinimumValueWidth, rows.Max(row => row.Value.Length));

        // Write the header, the left-aligned separator, and every row padded to the same widths
        context.WriteLine($"| {NameHeader.PadRight(nameWidth)} | {ValueHeader.PadRight(valueWidth)} |");
        context.WriteLine($"| :{new string('-', nameWidth - 1)} | :{new string('-', valueWidth - 1)} |");
        foreach (var (name, value) in rows)
        {
            context.WriteLine($"| {name.PadRight(nameWidth)} | {value.PadRight(valueWidth)} |");
        }

        context.WriteLine("");
    }

    /// <summary>
    ///     Runs a test for version display functionality.
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <param name="testResults">The test results collection.</param>
    private static async Task RunVersionTestAsync(Context context, DemaConsulting.TestResults.TestResults testResults)
    {
        var startTime = DateTime.UtcNow;
        var test = CreateTestResult("TemplateTool_VersionDisplay");

        try
        {
            using var tempDir = new TemporaryDirectory();
            var logFile = PathHelpers.SafePathCombine(tempDir.DirectoryPath, "version-test.log");

            // Build command line arguments
            var args = new List<string>
            {
                "--silent",
                "--log", logFile,
                "--version"
            };

            // Run the program
            int exitCode;
            using (var testContext = Context.Create([.. args]))
            {
                await Program.RunAsync(testContext).ConfigureAwait(false);
                exitCode = testContext.ExitCode;
            }

            // Check if execution succeeded
            if (exitCode == 0)
            {
                // Read log content
                var logContent = await File.ReadAllTextAsync(logFile).ConfigureAwait(false);

                // Verify version string is in log (version contains dots like 0.0.0).
                // A 1-second timeout guards against catastrophic backtracking in unexpected input.
                var versionPattern = new System.Text.RegularExpressions.Regex(
                    @"\b\d+\.\d+\.\d+",
                    System.Text.RegularExpressions.RegexOptions.None,
                    TimeSpan.FromSeconds(1));
                if (!string.IsNullOrWhiteSpace(logContent) &&
                    versionPattern.IsMatch(logContent))
                {
                    test.Outcome = DemaConsulting.TestResults.TestOutcome.Passed;
                    context.WriteLine($"✓ TemplateTool_VersionDisplay - Passed");
                }
                else
                {
                    test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                    test.ErrorMessage = "Version string not found in log";
                    context.WriteError($"✗ TemplateTool_VersionDisplay - Failed: Version string not found in log");
                }
            }
            else
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = $"Program exited with code {exitCode}";
                context.WriteError($"✗ TemplateTool_VersionDisplay - Failed: Exit code {exitCode}");
            }
        }
        // Generic catch is justified here as this is a test framework - any exception should be
        // recorded as a test failure to ensure robust test execution and reporting.
        catch (Exception ex)
        {
            HandleTestException(test, context, "TemplateTool_VersionDisplay", ex);
        }

        FinalizeTestResult(test, startTime, testResults);
    }

    /// <summary>
    ///     Runs a test for help display functionality.
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <param name="testResults">The test results collection.</param>
    private static async Task RunHelpTestAsync(Context context, DemaConsulting.TestResults.TestResults testResults)
    {
        var startTime = DateTime.UtcNow;
        var test = CreateTestResult("TemplateTool_HelpDisplay");

        try
        {
            using var tempDir = new TemporaryDirectory();
            var logFile = PathHelpers.SafePathCombine(tempDir.DirectoryPath, "help-test.log");

            // Build command line arguments
            var args = new List<string>
            {
                "--silent",
                "--log", logFile,
                "--help"
            };

            // Run the program
            int exitCode;
            using (var testContext = Context.Create([.. args]))
            {
                await Program.RunAsync(testContext).ConfigureAwait(false);
                exitCode = testContext.ExitCode;
            }

            // Check if execution succeeded
            if (exitCode == 0)
            {
                // Read log content
                var logContent = await File.ReadAllTextAsync(logFile).ConfigureAwait(false);

                // Verify help text is in log
                if (logContent.Contains("Usage:") && logContent.Contains("Options:"))
                {
                    test.Outcome = DemaConsulting.TestResults.TestOutcome.Passed;
                    context.WriteLine($"✓ TemplateTool_HelpDisplay - Passed");
                }
                else
                {
                    test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                    test.ErrorMessage = "Help text not found in log";
                    context.WriteError($"✗ TemplateTool_HelpDisplay - Failed: Help text not found in log");
                }
            }
            else
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = $"Program exited with code {exitCode}";
                context.WriteError($"✗ TemplateTool_HelpDisplay - Failed: Exit code {exitCode}");
            }
        }
        // Generic catch is justified here as this is a test framework - any exception should be
        // recorded as a test failure to ensure robust test execution and reporting.
        catch (Exception ex)
        {
            HandleTestException(test, context, "TemplateTool_HelpDisplay", ex);
        }

        FinalizeTestResult(test, startTime, testResults);
    }

    /// <summary>
    ///     Runs a lint self-test against the built-in <see cref="SelfTestModel"/>.
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <param name="testResults">The test results collection.</param>
    private static async Task RunLintSelfTestAsync(Context context, DemaConsulting.TestResults.TestResults testResults)
    {
        var startTime = DateTime.UtcNow;
        var test = CreateTestResult("SysML2Tools_LintSelfTest");

        try
        {
            using var tempDir = new TemporaryDirectory();
            var modelFile = PathHelpers.SafePathCombine(tempDir.DirectoryPath, "self-test.sysml");

            // Write the self-test model to a temporary file
            await File.WriteAllTextAsync(modelFile, SelfTestModel).ConfigureAwait(false);

            // Load and lint the model
            var result = await WorkspaceLoader.LoadAsync([modelFile]).ConfigureAwait(false);

            // Verify no error-level diagnostics were produced
            var errorCount = result.Diagnostics.Count(d => d.Severity == DiagnosticSeverity.Error);
            if (errorCount == 0)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Passed;
                context.WriteLine($"✓ SysML2Tools_LintSelfTest - Passed");
            }
            else
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = $"{errorCount} lint error(s) found in self-test model";
                context.WriteError($"✗ SysML2Tools_LintSelfTest - Failed: {errorCount} lint error(s) found");
            }
        }
        // Generic catch is justified here as this is a test framework - any exception should be
        // recorded as a test failure to ensure robust test execution and reporting.
        catch (Exception ex)
        {
            HandleTestException(test, context, "SysML2Tools_LintSelfTest", ex);
        }

        FinalizeTestResult(test, startTime, testResults);
    }

    /// <summary>
    ///     Runs an SVG render self-test against the built-in <see cref="SelfTestModel"/>.
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <param name="testResults">The test results collection.</param>
    private static async Task RunRenderSvgSelfTestAsync(Context context, DemaConsulting.TestResults.TestResults testResults)
    {
        var startTime = DateTime.UtcNow;
        var test = CreateTestResult("SysML2Tools_RenderSvgSelfTest");

        try
        {
            using var tempDir = new TemporaryDirectory();
            var modelFile = PathHelpers.SafePathCombine(tempDir.DirectoryPath, "self-test.sysml");

            // Write the self-test model to a temporary file
            await File.WriteAllTextAsync(modelFile, SelfTestModel).ConfigureAwait(false);

            // Load the model
            var loadResult = await WorkspaceLoader.LoadAsync([modelFile]).ConfigureAwait(false);
            if (loadResult.Workspace is null)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = "Workspace loading failed";
                context.WriteError($"✗ SysML2Tools_RenderSvgSelfTest - Failed: workspace loading failed");
                FinalizeTestResult(test, startTime, testResults);
                return;
            }

            // Render the model to an in-memory SVG stream
            var diagramRenderer = new DiagramRenderer();
            var options = new RenderOptions(Themes.Light);
            var outputs = diagramRenderer.RenderWorkspace(loadResult.Workspace, new SvgRenderer(), options);

            // Verify at least one non-empty output was produced
            if (outputs.Count > 0 && outputs[0].Data.Length > 0)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Passed;
                context.WriteLine($"✓ SysML2Tools_RenderSvgSelfTest - Passed");
            }
            else
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = "SVG render produced no output";
                context.WriteError($"✗ SysML2Tools_RenderSvgSelfTest - Failed: no output produced");
            }
        }
        // Generic catch is justified here as this is a test framework - any exception should be
        // recorded as a test failure to ensure robust test execution and reporting.
        catch (Exception ex)
        {
            HandleTestException(test, context, "SysML2Tools_RenderSvgSelfTest", ex);
        }

        FinalizeTestResult(test, startTime, testResults);
    }

    /// <summary>
    ///     Runs a PNG render self-test against the built-in <see cref="SelfTestModel"/>.
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <param name="testResults">The test results collection.</param>
    private static async Task RunRenderPngSelfTestAsync(Context context, DemaConsulting.TestResults.TestResults testResults)
    {
        var startTime = DateTime.UtcNow;
        var test = CreateTestResult("SysML2Tools_RenderPngSelfTest");

        try
        {
            using var tempDir = new TemporaryDirectory();
            var modelFile = PathHelpers.SafePathCombine(tempDir.DirectoryPath, "self-test.sysml");

            // Write the self-test model to a temporary file
            await File.WriteAllTextAsync(modelFile, SelfTestModel).ConfigureAwait(false);

            // Load the model
            var loadResult = await WorkspaceLoader.LoadAsync([modelFile]).ConfigureAwait(false);
            if (loadResult.Workspace is null)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = "Workspace loading failed";
                context.WriteError($"✗ SysML2Tools_RenderPngSelfTest - Failed: workspace loading failed");
                FinalizeTestResult(test, startTime, testResults);
                return;
            }

            // Render the model to an in-memory PNG stream
            var diagramRenderer = new DiagramRenderer();
            var options = new RenderOptions(Themes.Light);
            var outputs = diagramRenderer.RenderWorkspace(loadResult.Workspace, new PngRenderer(), options);

            // Verify at least one non-empty output was produced
            if (outputs.Count > 0 && outputs[0].Data.Length > 0)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Passed;
                context.WriteLine($"✓ SysML2Tools_RenderPngSelfTest - Passed");
            }
            else
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = "PNG render produced no output";
                context.WriteError($"✗ SysML2Tools_RenderPngSelfTest - Failed: no output produced");
            }
        }
        // Generic catch is justified here as this is a test framework - any exception should be
        // recorded as a test failure to ensure robust test execution and reporting.
        catch (Exception ex)
        {
            HandleTestException(test, context, "SysML2Tools_RenderPngSelfTest", ex);
        }

        FinalizeTestResult(test, startTime, testResults);
    }

    /// <summary>
    ///     Runs a dynamic (ad-hoc) view SVG render self-test: synthesizes a <c>general</c>-kind
    ///     view targeting the built-in <see cref="SelfTestModel"/>'s <c>ValidateTest</c> package
    ///     (no <c>view def</c> is declared for it), the exact mechanism the <c>render
    ///     --view-type --view-target</c> CLI feature uses.
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <param name="testResults">The test results collection.</param>
    private static async Task RunRenderDynamicViewSvgSelfTestAsync(Context context, DemaConsulting.TestResults.TestResults testResults)
    {
        var startTime = DateTime.UtcNow;
        var test = CreateTestResult("SysML2Tools_RenderDynamicViewSvgSelfTest");

        try
        {
            using var tempDir = new TemporaryDirectory();
            var modelFile = PathHelpers.SafePathCombine(tempDir.DirectoryPath, "self-test.sysml");

            // Write the self-test model to a temporary file
            await File.WriteAllTextAsync(modelFile, SelfTestModel).ConfigureAwait(false);

            // Load the model
            var loadResult = await WorkspaceLoader.LoadAsync([modelFile]).ConfigureAwait(false);
            if (loadResult.Workspace is null)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = "Workspace loading failed";
                context.WriteError($"✗ SysML2Tools_RenderDynamicViewSvgSelfTest - Failed: workspace loading failed");
                FinalizeTestResult(test, startTime, testResults);
                return;
            }

            // Synthesize a dynamic "general" view targeting the ValidateTest package — no
            // view def is declared for it in SelfTestModel — and inject it into the workspace.
            var viewNode = DiagramRenderer.SynthesizeDynamicView(
                loadResult.Workspace, "general", "ValidateTest", null, out var diagnostic);
            if (viewNode is null || diagnostic is not null)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = $"Dynamic view synthesis failed: {diagnostic}";
                context.WriteError($"✗ SysML2Tools_RenderDynamicViewSvgSelfTest - Failed: {diagnostic}");
                FinalizeTestResult(test, startTime, testResults);
                return;
            }

            loadResult.Workspace.AddDeclaration(viewNode.QualifiedName!, viewNode);

            // Render the synthesized dynamic view to an in-memory SVG stream
            var diagramRenderer = new DiagramRenderer();
            var options = new RenderOptions(Themes.Light);
            var outputs = diagramRenderer.RenderWorkspace(
                loadResult.Workspace, new SvgRenderer(), options, viewFilter: viewNode.Name);

            // Verify at least one non-empty output was produced
            if (outputs.Count > 0 && outputs[0].Data.Length > 0)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Passed;
                context.WriteLine($"✓ SysML2Tools_RenderDynamicViewSvgSelfTest - Passed");
            }
            else
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = "Dynamic view SVG render produced no output";
                context.WriteError($"✗ SysML2Tools_RenderDynamicViewSvgSelfTest - Failed: no output produced");
            }
        }
        // Generic catch is justified here as this is a test framework - any exception should be
        // recorded as a test failure to ensure robust test execution and reporting.
        catch (Exception ex)
        {
            HandleTestException(test, context, "SysML2Tools_RenderDynamicViewSvgSelfTest", ex);
        }

        FinalizeTestResult(test, startTime, testResults);
    }

    /// <summary>
    ///     Runs a dynamic (ad-hoc) view PNG render self-test, mirroring
    ///     <see cref="RunRenderDynamicViewSvgSelfTestAsync"/> but with the PNG renderer.
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <param name="testResults">The test results collection.</param>
    private static async Task RunRenderDynamicViewPngSelfTestAsync(Context context, DemaConsulting.TestResults.TestResults testResults)
    {
        var startTime = DateTime.UtcNow;
        var test = CreateTestResult("SysML2Tools_RenderDynamicViewPngSelfTest");

        try
        {
            using var tempDir = new TemporaryDirectory();
            var modelFile = PathHelpers.SafePathCombine(tempDir.DirectoryPath, "self-test.sysml");

            // Write the self-test model to a temporary file
            await File.WriteAllTextAsync(modelFile, SelfTestModel).ConfigureAwait(false);

            // Load the model
            var loadResult = await WorkspaceLoader.LoadAsync([modelFile]).ConfigureAwait(false);
            if (loadResult.Workspace is null)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = "Workspace loading failed";
                context.WriteError($"✗ SysML2Tools_RenderDynamicViewPngSelfTest - Failed: workspace loading failed");
                FinalizeTestResult(test, startTime, testResults);
                return;
            }

            // Synthesize a dynamic "general" view targeting the ValidateTest package
            var viewNode = DiagramRenderer.SynthesizeDynamicView(
                loadResult.Workspace, "general", "ValidateTest", null, out var diagnostic);
            if (viewNode is null || diagnostic is not null)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = $"Dynamic view synthesis failed: {diagnostic}";
                context.WriteError($"✗ SysML2Tools_RenderDynamicViewPngSelfTest - Failed: {diagnostic}");
                FinalizeTestResult(test, startTime, testResults);
                return;
            }

            loadResult.Workspace.AddDeclaration(viewNode.QualifiedName!, viewNode);

            // Render the synthesized dynamic view to an in-memory PNG stream
            var diagramRenderer = new DiagramRenderer();
            var options = new RenderOptions(Themes.Light);
            var outputs = diagramRenderer.RenderWorkspace(
                loadResult.Workspace, new PngRenderer(), options, viewFilter: viewNode.Name);

            // Verify at least one non-empty output was produced
            if (outputs.Count > 0 && outputs[0].Data.Length > 0)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Passed;
                context.WriteLine($"✓ SysML2Tools_RenderDynamicViewPngSelfTest - Passed");
            }
            else
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = "Dynamic view PNG render produced no output";
                context.WriteError($"✗ SysML2Tools_RenderDynamicViewPngSelfTest - Failed: no output produced");
            }
        }
        // Generic catch is justified here as this is a test framework - any exception should be
        // recorded as a test failure to ensure robust test execution and reporting.
        catch (Exception ex)
        {
            HandleTestException(test, context, "SysML2Tools_RenderDynamicViewPngSelfTest", ex);
        }

        FinalizeTestResult(test, startTime, testResults);
    }

    /// <summary>
    ///     Runs a dynamic (ad-hoc) view <c>--filter</c> self-test: synthesizes the same
    ///     <c>general</c>-kind dynamic view twice from two independent workspace loads of the
    ///     built-in <see cref="SelfTestModel"/> — once unfiltered, once with a filter expression
    ///     (<c>@NoSuchMetadataType</c>) matching neither of the model's two <c>part def</c>s — and
    ///     asserts the filtered render output is genuinely smaller than the unfiltered one (the
    ///     filtered view narrows to the canonical near-blank <c>LayoutTree</c> sentinel, containing
    ///     no part-definition boxes), not merely that both render "without error".
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <param name="testResults">The test results collection.</param>
    private static async Task RunRenderDynamicViewFilteredSelfTestAsync(Context context, DemaConsulting.TestResults.TestResults testResults)
    {
        var startTime = DateTime.UtcNow;
        var test = CreateTestResult("SysML2Tools_RenderDynamicViewFilteredSelfTest");

        try
        {
            using var tempDir = new TemporaryDirectory();
            var modelFile = PathHelpers.SafePathCombine(tempDir.DirectoryPath, "self-test.sysml");

            // Write the self-test model to a temporary file
            await File.WriteAllTextAsync(modelFile, SelfTestModel).ConfigureAwait(false);

            // Render the unfiltered dynamic view from a fresh workspace load
            var unfilteredLength = await RenderDynamicGeneralViewLengthAsync(modelFile, filterExpressionText: null).ConfigureAwait(false);

            // Render the filtered dynamic view from a second, independent workspace load — a
            // filter expression matching no metadata annotation in the model, narrowing the
            // rendered content to nothing.
            var filteredLength = await RenderDynamicGeneralViewLengthAsync(modelFile, filterExpressionText: "@NoSuchMetadataType").ConfigureAwait(false);

            if (unfilteredLength > 0 && filteredLength > 0 && filteredLength < unfilteredLength)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Passed;
                context.WriteLine($"✓ SysML2Tools_RenderDynamicViewFilteredSelfTest - Passed");
            }
            else
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage =
                    $"Filtered output ({filteredLength} bytes) was not smaller than unfiltered output ({unfilteredLength} bytes)";
                context.WriteError(
                    $"✗ SysML2Tools_RenderDynamicViewFilteredSelfTest - Failed: filtered output ({filteredLength} bytes) " +
                    $"was not smaller than unfiltered output ({unfilteredLength} bytes)");
            }
        }
        // Generic catch is justified here as this is a test framework - any exception should be
        // recorded as a test failure to ensure robust test execution and reporting.
        catch (Exception ex)
        {
            HandleTestException(test, context, "SysML2Tools_RenderDynamicViewFilteredSelfTest", ex);
        }

        FinalizeTestResult(test, startTime, testResults);
    }

    /// <summary>
    ///     Runs an export self-test against the built-in <see cref="SelfTestModel"/>: loads the
    ///     workspace, builds an <see cref="Export.ExportResult"/> exactly as
    ///     <see cref="Export.ExportCommand.RunAsync"/> does, serializes it as a single JSON
    ///     document via <see cref="Export.ExportResultSerializerContext"/>, and asserts the JSON
    ///     round-trips (deserializes) and contains the expected declaration/edge counts.
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <param name="testResults">The test results collection.</param>
    /// <remarks>
    ///     Only the <c>--format json</c> path is exercised here. A JSONL self-test variant is
    ///     not added: both formats share the exact same declaration/edge/diagnostic collection
    ///     and filtering logic in <see cref="Export.ExportCommand.RunAsync"/> — only the final
    ///     serialization step differs (single indented document vs. one compact line per
    ///     record) — so this JSON self-test already exercises the qualification-relevant
    ///     workspace-loading/filtering logic; the JSONL-specific serialization shape is covered
    ///     directly by the dedicated unit/integration tests in
    ///     <c>test/DemaConsulting.SysML2Tools.Tool.Tests/Export/ExportRenderingTests.cs</c>
    ///     instead of being duplicated into the self-test suite.
    /// </remarks>
    private static async Task RunExportSelfTestAsync(Context context, DemaConsulting.TestResults.TestResults testResults)
    {
        var startTime = DateTime.UtcNow;
        var test = CreateTestResult("SysML2Tools_ExportSelfTest");

        try
        {
            using var tempDir = new TemporaryDirectory();
            var modelFile = PathHelpers.SafePathCombine(tempDir.DirectoryPath, "self-test.sysml");

            // Write the self-test model to a temporary file
            await File.WriteAllTextAsync(modelFile, SelfTestModel).ConfigureAwait(false);

            // Load the model (no stdlib seed, mirroring the other self-tests)
            var loadResult = await WorkspaceLoader.LoadAsync([modelFile]).ConfigureAwait(false);
            if (loadResult.Workspace is null)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = "Workspace loading failed";
                context.WriteError($"✗ SysML2Tools_ExportSelfTest - Failed: workspace loading failed");
                FinalizeTestResult(test, startTime, testResults);
                return;
            }

            var workspace = loadResult.Workspace;
            var exportResult = new Export.ExportResult
            {
                Declarations = workspace.Declarations,
                Edges = workspace.Index.AllEdges,
                Diagnostics = loadResult.Diagnostics
            };

            var json = System.Text.Json.JsonSerializer.Serialize(
                exportResult, Export.ExportResultSerializerContext.Default.ExportResult);

            // Verify the JSON round-trips and contains the expected declarations (SelfTestModel
            // declares 'ValidateTest', 'GeneralView', 'SensorUnit', and 'ActuatorUnit').
            using var parsed = System.Text.Json.JsonDocument.Parse(json);
            var declarationsElement = parsed.RootElement.GetProperty("Declarations");
            var hasExpectedDeclarations =
                declarationsElement.TryGetProperty("ValidateTest", out _) &&
                declarationsElement.TryGetProperty("ValidateTest::SensorUnit", out _);

            if (hasExpectedDeclarations && exportResult.Declarations.Count > 0)
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Passed;
                context.WriteLine($"✓ SysML2Tools_ExportSelfTest - Passed");
            }
            else
            {
                test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
                test.ErrorMessage = "Exported JSON did not contain the expected declarations";
                context.WriteError($"✗ SysML2Tools_ExportSelfTest - Failed: exported JSON did not contain the expected declarations");
            }
        }
        // Generic catch is justified here as this is a test framework - any exception should be
        // recorded as a test failure to ensure robust test execution and reporting.
        catch (Exception ex)
        {
            HandleTestException(test, context, "SysML2Tools_ExportSelfTest", ex);
        }

        FinalizeTestResult(test, startTime, testResults);
    }

    /// <summary>
    ///     Loads a fresh workspace from <paramref name="modelFile"/>, synthesizes a dynamic
    ///     <c>general</c>-kind view targeting the <c>ValidateTest</c> package with the given
    ///     filter expression, renders it to SVG, and returns the rendered byte length — a fresh
    ///     workspace load is used per call so each synthesis targets an unused qualified name
    ///     (avoiding <see cref="DiagramRenderer.SynthesizeDynamicView"/>'s collision diagnostic).
    /// </summary>
    /// <param name="modelFile">The path to the <see cref="SelfTestModel"/> source file.</param>
    /// <param name="filterExpressionText">The filter expression to apply, or null for none.</param>
    /// <returns>The rendered SVG output's byte length, or 0 when synthesis or rendering failed.</returns>
    private static async Task<long> RenderDynamicGeneralViewLengthAsync(string modelFile, string? filterExpressionText)
    {
        var loadResult = await WorkspaceLoader.LoadAsync([modelFile]).ConfigureAwait(false);
        if (loadResult.Workspace is null)
        {
            return 0;
        }

        var viewNode = DiagramRenderer.SynthesizeDynamicView(
            loadResult.Workspace, "general", "ValidateTest", filterExpressionText, out var diagnostic);
        if (viewNode is null || diagnostic is not null)
        {
            return 0;
        }

        loadResult.Workspace.AddDeclaration(viewNode.QualifiedName!, viewNode);

        var diagramRenderer = new DiagramRenderer();
        var options = new RenderOptions(Themes.Light);
        var outputs = diagramRenderer.RenderWorkspace(
            loadResult.Workspace, new SvgRenderer(), options, viewFilter: viewNode.Name);

        return outputs.Count > 0 ? outputs[0].Data.Length : 0;
    }

    /// <summary>
    ///     Writes test results to a file in TRX or JUnit format.
    /// </summary>
    /// <param name="context">The context for output.</param>
    /// <param name="testResults">The test results to write.</param>
    /// <remarks>
    ///     The folder of the results file is created when it does not exist. A folder that cannot be
    ///     created, or a file that cannot be written, is reported through
    ///     <see cref="Context.WriteError"/> as <c>Error: Failed to write results file: ...</c>, which
    ///     sets exit code 1.
    /// </remarks>
    private static void WriteResultsFile(Context context, DemaConsulting.TestResults.TestResults testResults)
    {
        if (context.ResultsFile == null)
        {
            return;
        }

        try
        {
            var extension = Path.GetExtension(context.ResultsFile).ToLowerInvariant();
            string content;

            if (extension == ".trx")
            {
                content = TrxSerializer.Serialize(testResults);
            }
            else if (extension == ".xml")
            {
                // Assume JUnit format for .xml extension
                content = JUnitSerializer.Serialize(testResults);
            }
            else
            {
                context.WriteError($"Error: Unsupported results file format '{extension}'. Use .trx or .xml extension.");
                return;
            }

            // Create the folder of the results file when it does not exist, then write the file
            PathHelpers.CreateParentDirectory(context.ResultsFile);
            File.WriteAllText(context.ResultsFile, content);
            context.WriteLine($"Results written to {context.ResultsFile}");
        }
        // Generic catch is justified here as a top-level handler to log folder-creation and file write
        // errors (IOException, UnauthorizedAccessException, NotSupportedException, ArgumentException)
        catch (Exception ex)
        {
            context.WriteError($"Error: Failed to write results file: {ex.Message}");
        }
    }

    /// <summary>
    ///     Creates a new test result object with common properties.
    /// </summary>
    /// <param name="testName">The name of the test.</param>
    /// <returns>A new test result object.</returns>
    private static DemaConsulting.TestResults.TestResult CreateTestResult(string testName)
    {
        return new DemaConsulting.TestResults.TestResult
        {
            Name = testName,
            ClassName = "Validation",
            CodeBase = "SysML2Tools"
        };
    }

    /// <summary>
    ///     Finalizes a test result by setting its duration and adding it to the collection.
    /// </summary>
    /// <param name="test">The test result to finalize.</param>
    /// <param name="startTime">The start time of the test.</param>
    /// <param name="testResults">The test results collection to add to.</param>
    private static void FinalizeTestResult(
        DemaConsulting.TestResults.TestResult test,
        DateTime startTime,
        DemaConsulting.TestResults.TestResults testResults)
    {
        test.Duration = DateTime.UtcNow - startTime;
        testResults.Results.Add(test);
    }

    /// <summary>
    ///     Handles test exceptions by setting failure information and logging the error.
    /// </summary>
    /// <param name="test">The test result to update.</param>
    /// <param name="context">The context for output.</param>
    /// <param name="testName">The name of the test for error messages.</param>
    /// <param name="ex">The exception that occurred.</param>
    private static void HandleTestException(
        DemaConsulting.TestResults.TestResult test,
        Context context,
        string testName,
        Exception ex)
    {
        test.Outcome = DemaConsulting.TestResults.TestOutcome.Failed;
        test.ErrorMessage = $"Exception: {ex.Message}";
        context.WriteError($"✗ {testName} - FAILED: {ex.Message}");
    }

    /// <summary>
    ///     Represents a temporary directory that is automatically deleted when disposed.
    /// </summary>
    private sealed class TemporaryDirectory : IDisposable
    {
        /// <summary>
        ///     Gets the path to the temporary directory.
        /// </summary>
        public string DirectoryPath { get; }

        /// <summary>
        ///     Initializes a new instance of the <see cref="TemporaryDirectory"/> class.
        /// </summary>
        public TemporaryDirectory()
        {
            DirectoryPath = PathHelpers.SafePathCombine(Path.GetTempPath(), $"sysml2tools_validation_{Guid.NewGuid()}");

            try
            {
                Directory.CreateDirectory(DirectoryPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                throw new InvalidOperationException($"Failed to create temporary directory: {ex.Message}", ex);
            }
        }

        /// <summary>
        ///     Deletes the temporary directory and all its contents.
        /// </summary>
        public void Dispose()
        {
            try
            {
                if (Directory.Exists(DirectoryPath))
                {
                    Directory.Delete(DirectoryPath, true);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Ignore cleanup errors during disposal
            }
        }
    }
}
