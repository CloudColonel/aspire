// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Aspire.Cli.DotNet;

namespace Aspire.Cli.Tests.TestServices;

internal sealed class TestDotNetRuntimeSelector(IDotNetSdkInstaller sdkInstaller) : IDotNetRuntimeSelector
{
    public string DotNetExecutablePath => "dotnet";

    public DotNetRuntimeMode Mode { get; private set; } = DotNetRuntimeMode.System;

    public async Task<bool> InitializeAsync(CancellationToken cancellationToken = default)
    {
        var available = await sdkInstaller.CheckAsync(cancellationToken);
        return available;
    }

    public IDictionary<string, string> GetEnvironmentVariables()
    {
        return new Dictionary<string, string>();
    }
}
