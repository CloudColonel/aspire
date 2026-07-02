// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Aspire.Cli.DotNet;

namespace Aspire.Cli.Tests.TestServices;

internal sealed class TestDotNetRuntimeSelector : IDotNetRuntimeSelector
{
    public string DotNetExecutablePath { get; set; } = "dotnet";
    public DotNetRuntimeMode Mode { get; set; } = DotNetRuntimeMode.System;
    public bool IsInitialized { get; set; } = false;

    public Task<bool> InitializeAsync(CancellationToken cancellationToken = default)
    {
        IsInitialized = true;
        return Task.FromResult(true);
    }

    public IDictionary<string, string> GetEnvironmentVariables()
    {
        return new Dictionary<string, string>();
    }
}
