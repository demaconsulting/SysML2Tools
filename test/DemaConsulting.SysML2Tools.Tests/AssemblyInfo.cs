// <copyright file="AssemblyInfo.cs" company="DemaConsulting">
// Copyright (c) DemaConsulting. All rights reserved.
// </copyright>

namespace DemaConsulting.SysML2Tools.Tests;

// Test classes marked [Collection("Sequential")] must not run in parallel with each other.
/// <summary>
/// Defines the Sequential test collection.
/// Tests in this collection are disabled from running in parallel, so classes that share
/// process-wide state (Console output, the exit code, the current directory, environment
/// variables, or fixed file paths) cannot race each other.
/// </summary>
[CollectionDefinition("Sequential", DisableParallelization = true)]
public sealed class SequentialCollection { }
