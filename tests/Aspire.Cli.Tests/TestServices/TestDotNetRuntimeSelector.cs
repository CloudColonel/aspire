// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Aspire.Cli.DotNet;

namespace Aspire.Cli.Tests.TestServices;

internal sealed class TestDotNetRuntimeSelector : IDotNetRuntimeSelector
{
    public Func<CancellationToken, Task<bool>>? InitializeAsyncCallback { get; set; }

    public string DotNetExecutablePath => "dotnet";

    public DotNetRuntimeMode Mode => DotNetRuntimeMode.System;

    public bool IsInitialized { get; private set; }

    public async Task<bool> InitializeAsync(CancellationToken cancellationToken = default)
    {
        bool result;

        if (InitializeAsyncCallback != null)
        {
            result = await InitializeAsyncCallback(cancellationToken);
        }
        else
        {
            result = true; // Default to SDK available
        }

        IsInitialized = result;
        return result;
    }

    public IDictionary<string, string> GetEnvironmentVariables() => new Dictionary<string, string>();
}
