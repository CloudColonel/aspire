// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Aspire.Cli.DotNet;

namespace Aspire.Cli.Tests.TestServices;

internal sealed class TestDotNetSdkInstaller : IDotNetSdkInstaller
{
    public Func<string, CancellationToken, bool>? CheckAsyncCallback { get; set; }
    public Func<string, string, CancellationToken, bool>? CheckAsyncWithVersionCallback { get; set; }
    public Func<CancellationToken, Task>? InstallAsyncCallback { get; set; }

    public Task<bool> CheckAsync(string dotnetPath, CancellationToken cancellationToken = default)
    {
        return CheckAsyncCallback != null
            ? Task.FromResult(CheckAsyncCallback(dotnetPath, cancellationToken))
            : Task.FromResult(true); // Default to SDK available
    }

    public Task<bool> CheckAsync(string dotnetPath, string minimumVersion, CancellationToken cancellationToken = default)
    {
        return CheckAsyncWithVersionCallback != null
            ? Task.FromResult(CheckAsyncWithVersionCallback(dotnetPath, minimumVersion, cancellationToken))
            : Task.FromResult(true); // Default to SDK available
    }

    public Task InstallAsync(CancellationToken cancellationToken = default)
    {
        return InstallAsyncCallback != null
            ? InstallAsyncCallback(cancellationToken)
            : throw new NotImplementedException();
    }
}
