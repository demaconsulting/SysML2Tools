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

using DemaConsulting.SysML2Tools.Parser;
using DemaConsulting.SysML2Tools.Utilities;

namespace DemaConsulting.SysML2Tools.Tests;

/// <summary>
///     Subsystem tests for the Utilities subsystem covering PathHelpers and DiagnosticFormatter
///     integration workflows.
/// </summary>
[Collection("Sequential")]
public class UtilitiesSubsystemTests
{
    /// <summary>
    ///     Test that utilities subsystem can handle path combination workflows.
    /// </summary>
    [Fact]
    public void UtilitiesSubsystem_PathResolutionWorkflow_ValidPaths_ResolvesCorrectly()
    {
        // Arrange: setup base path and test paths for path combination testing
        var basePath = Path.GetTempPath();
        var testPaths = new[]
        {
            "test.txt",
            "subdirectory/test.txt",
            "nested/dir/test.txt"
        };

        // Act & Assert: combine each test path with base path and verify results are valid absolute paths
        foreach (var testPath in testPaths)
        {
            var combinedPath = PathHelpers.SafePathCombine(basePath, testPath);
            var fullBasePath = Path.GetFullPath(basePath);
            var fullCombinedPath = Path.GetFullPath(combinedPath);
            var relativePath = Path.GetRelativePath(fullBasePath, fullCombinedPath);

            Assert.True(Path.IsPathFullyQualified(combinedPath),
                $"SafePathCombine should return absolute path for {testPath}");
            Assert.False(
                Path.IsPathRooted(relativePath) ||
                relativePath.Equals("..", StringComparison.Ordinal) ||
                relativePath.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
                relativePath.StartsWith(".." + Path.AltDirectorySeparatorChar, StringComparison.Ordinal),
                $"Combined path should be within base directory for {testPath}");
        }
    }

    /// <summary>
    ///     Test that utilities subsystem rejects dangerous path traversal attempts.
    /// </summary>
    [Fact]
    public void UtilitiesSubsystem_PathTraversalValidation_DangerousPaths_ThrowsException()
    {
        // Arrange: setup base path and dangerous path traversal attempts
        var basePath = Path.GetTempPath();
        var dangerousPaths = new[]
        {
            "../escape.txt",
            "../../escape.txt",
            "subdir/../../../escape.txt"
        };

        // Act & Assert: attempt path traversal and verify exceptions are thrown
        foreach (var dangerousPath in dangerousPaths)
        {
            Assert.Throws<ArgumentException>(() =>
                PathHelpers.SafePathCombine(basePath, dangerousPath));
        }
    }

    /// <summary>
    ///     Test that utilities subsystem rejects absolute path injection at the subsystem level.
    /// </summary>
    [Fact]
    public void UtilitiesSubsystem_AbsolutePathRejection_ThrowsException()
    {
        // Arrange: setup base path and absolute path injection attempts
        var basePath = Path.GetTempPath();
        var absolutePaths = new List<string> { "/etc/passwd" };
        if (OperatingSystem.IsWindows())
        {
            absolutePaths.Add(@"C:\Windows\System32\file.txt");
        }

        // Act & Assert: attempt absolute path injection and verify exceptions are thrown
        foreach (var absolutePath in absolutePaths)
        {
            Assert.Throws<ArgumentException>(() =>
                PathHelpers.SafePathCombine(basePath, absolutePath));
        }
    }

    /// <summary>
    ///     Test that utilities subsystem can handle directory creation workflows.
    /// </summary>
    [Fact]
    public void UtilitiesSubsystem_DirectoryCreationWorkflow_ValidPaths_CreatesDirectories()
    {
        // Arrange: setup temp directory and unique root directories for cleanup tracking
        var tempDir = Path.GetTempPath();
        var rootDir1 = PathHelpers.SafePathCombine(tempDir, $"test_{Guid.NewGuid()}");
        var rootDir2 = PathHelpers.SafePathCombine(tempDir, $"nested_{Guid.NewGuid()}");
        var testDirs = new[]
        {
            rootDir1,
            PathHelpers.SafePathCombine(rootDir2, "subdirectory")
        };

        try
        {
            // Act & Assert: create directories and verify they exist
            foreach (var testDir in testDirs)
            {
                Directory.CreateDirectory(testDir);

                Assert.True(Directory.Exists(testDir),
                    $"Directory should be created successfully: {testDir}");
            }
        }
        finally
        {
            // Cleanup: delete only the root directories created by this test
            foreach (var rootDir in new[] { rootDir1, rootDir2 })
            {
                if (Directory.Exists(rootDir))
                {
                    Directory.Delete(rootDir, true);
                }
            }
        }
    }

    /// <summary>
    ///     Test that utilities subsystem formats diagnostics of every severity, whether located
    ///     or not, as single console lines in the shared compiler-style shape.
    /// </summary>
    [Fact]
    public void UtilitiesSubsystem_DiagnosticFormatting_MixedDiagnostics_FormatsEachAsOneLine()
    {
        // Arrange: located diagnostics of each severity plus one that is not tied to a file
        var diagnostics = new[]
        {
            new SysmlDiagnostic("a.sysml", 1, 0, DiagnosticSeverity.Info, "hint"),
            new SysmlDiagnostic("dir/b.sysml", 12, 7, DiagnosticSeverity.Warning, "Unresolved reference: 'X'"),
            new SysmlDiagnostic("c.sysml", 3, 4, DiagnosticSeverity.Error, "mismatched input"),
            new SysmlDiagnostic(string.Empty, 0, 0, DiagnosticSeverity.Warning, "no file"),
        };

        // Act: format each diagnostic
        var lines = diagnostics.Select(DiagnosticFormatter.Format).ToList();

        // Assert: one line each, located ones in path(line,col): severity: message shape
        Assert.Equal(
            [
                "a.sysml(1,0): info: hint",
                "dir/b.sysml(12,7): warning: Unresolved reference: 'X'",
                "c.sysml(3,4): error: mismatched input",
                "warning: no file",
            ],
            lines);
        Assert.All(lines, line => Assert.DoesNotContain('\n', line));
    }

    /// <summary>
    ///     Test that the utilities subsystem prepares an output file path in a folder that does not exist yet.
    /// </summary>
    [Fact]
    public void UtilitiesSubsystem_OutputFileWorkflow_MissingFolder_CreatesFolderForFile()
    {
        // Arrange: a safe output path below a folder that does not exist
        var rootDir = PathHelpers.SafePathCombine(Path.GetTempPath(), $"output_{Guid.NewGuid()}");
        var outputFile = PathHelpers.SafePathCombine(rootDir, "reports/result.txt");
        try
        {
            // Act: create the folder of the output file, then write the file
            PathHelpers.CreateParentDirectory(outputFile);
            File.WriteAllText(outputFile, "result");

            // Assert: the file was written into the new folder
            Assert.Equal("result", File.ReadAllText(outputFile));
        }
        finally
        {
            if (Directory.Exists(rootDir))
            {
                Directory.Delete(rootDir, true);
            }
        }
    }
}

