// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Globalization;
using Aspire.Cli.DotNet;
using Aspire.Cli.Interaction;
using Aspire.Cli.Resources;

namespace Aspire.Cli.Utils;

/// <summary>
/// Helper class for managing SDK installation UX and user interaction.
/// </summary>
internal static class SdkInstallHelper
{
    /// <summary>
    /// Ensures that the .NET SDK is installed and available.
    /// Uses the runtime selector to check whether a valid SDK (system, private, or custom) is available,
    /// initializing it if not already done. This avoids re-checking the system PATH when a private SDK
    /// was already installed and configured by the runtime selector.
    /// </summary>
    /// <param name="interactionService">The interaction service for user communication.</param>
    /// <param name="runtimeSelector">The runtime selector for managing SDK selection and installation.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the SDK is available or was successfully installed, false otherwise.</returns>
    public static async Task<bool> EnsureSdkInstalledAsync(
        IInteractionService interactionService,
        IDotNetRuntimeSelector runtimeSelector,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(interactionService);
        ArgumentNullException.ThrowIfNull(runtimeSelector);

        // Initialize the runtime selector. If it was already initialized (called from Program.cs startup),
        // this checks the cached state and returns quickly. The runtime selector handles all modes
        // (system, private, custom), so if it returns true, the SDK is available via the configured path.
        var isInitialized = await runtimeSelector.InitializeAsync(cancellationToken);

        if (!isInitialized)
        {
            var sdkErrorMessage = string.Format(CultureInfo.InvariantCulture, ErrorStrings.MininumSdkVersionMissing, DotNetSdkInstaller.MinimumSdkVersion);
            interactionService.DisplayError(sdkErrorMessage);
            return false;
        }

        return true;
    }
}
