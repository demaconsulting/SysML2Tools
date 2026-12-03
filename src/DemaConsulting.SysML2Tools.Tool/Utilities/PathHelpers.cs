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

namespace DemaConsulting.SysML2Tools.Utilities;

/// <summary>
///     Helper utilities for safe path operations.
/// </summary>
internal static class PathHelpers
{
    /// <summary>
    ///     Safely combines two paths, ensuring the resolved combined path stays within the base directory.
    /// </summary>
    /// <param name="basePath">The base path.</param>
    /// <param name="relativePath">The relative path to combine.</param>
    /// <returns>The combined path.</returns>
    /// <remarks>
    ///     Provides a security boundary for caller-supplied path components. Stateless and thread-safe.
    ///     Performs no file-system I/O; only string-level path normalization is applied.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="basePath"/> or <paramref name="relativePath"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    ///     Thrown when the resolved combined path escapes the base directory, or when a supplied path is invalid.
    /// </exception>
    /// <exception cref="NotSupportedException">Thrown when a supplied path contains an unsupported format.</exception>
    /// <exception cref="PathTooLongException">Thrown when the combined or resolved path exceeds the system-defined maximum length.</exception>
    internal static string SafePathCombine(string basePath, string relativePath)
    {
        // Validate inputs
        ArgumentNullException.ThrowIfNull(basePath);
        ArgumentNullException.ThrowIfNull(relativePath);

        // Combine the paths (preserves the caller's relative/absolute style)
        var combinedPath = Path.Combine(basePath, relativePath);

        // Security check: resolve both paths to absolute form and verify the combined
        // path is still inside the base directory. Path.GetRelativePath handles root
        // paths, platform case-sensitivity, and directory-separator normalization natively.
        var absoluteBase = Path.GetFullPath(basePath);
        var absoluteCombined = Path.GetFullPath(combinedPath);
        var checkRelative = Path.GetRelativePath(absoluteBase, absoluteCombined);

        if (string.Equals(checkRelative, "..", StringComparison.Ordinal)
            || checkRelative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            || checkRelative.StartsWith(".." + Path.AltDirectorySeparatorChar, StringComparison.Ordinal)
            || Path.IsPathRooted(checkRelative))
        {
            throw new ArgumentException($"Invalid path component: {relativePath}", nameof(relativePath));
        }

        return combinedPath;
    }

    /// <summary>
    ///     Creates the folder that will hold an output file, when that folder does not exist.
    /// </summary>
    /// <param name="filePath">
    ///     Path of the output file (absolute or relative to the current directory). Must not be null.
    ///     A bare file name refers to the current folder, which already exists.
    /// </param>
    /// <remarks>
    ///     Every output path the tool writes (the log file, the results file, and the files written by the
    ///     <c>render</c>, <c>query</c>, and <c>export</c> commands) goes through this helper first, so writing
    ///     into a folder that does not exist yet works the way users expect instead of failing. Creates all
    ///     missing folders on the path; an existing folder is left as it is. Not thread-safe against a
    ///     concurrent delete of the same folder.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="filePath"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="filePath"/> is empty, only white space, or not a valid path.
    /// </exception>
    /// <exception cref="IOException">
    ///     Thrown when the folder cannot be created, for example because a file has the folder's name.
    /// </exception>
    /// <exception cref="UnauthorizedAccessException">Thrown when the caller may not create the folder.</exception>
    /// <exception cref="NotSupportedException">Thrown when the path has an unsupported format.</exception>
    internal static void CreateParentDirectory(string filePath)
    {
        // Validate input: an empty or blank file name names no file, so it has no folder to create
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        // Find the folder of the file; only a root path has none
        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (string.IsNullOrEmpty(directory))
        {
            return;
        }

        // Create every missing folder on the path (no effect when the folder exists)
        Directory.CreateDirectory(directory);
    }
}
