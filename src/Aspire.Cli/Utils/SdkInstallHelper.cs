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
    /// Ensures that the .NET SDK is installed and available. When a private or custom SDK has
    /// already been selected by the <see cref="IDotNetRuntimeSelector"/>, the system PATH check
    /// is skipped because the SDK was already verified during runtime selector initialization.
    /// </summary>
    /// <param name="sdkInstaller">The SDK installer service.</param>
    /// <param name="interactionService">The interaction service for user communication.</param>
    /// <param name="runtimeSelector">The runtime selector that has already been initialized.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the SDK is available, false otherwise.</returns>
    public static async Task<bool> EnsureSdkInstalledAsync(
        IDotNetSdkInstaller sdkInstaller,
        IInteractionService interactionService,
        IDotNetRuntimeSelector runtimeSelector,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sdkInstaller);
        ArgumentNullException.ThrowIfNull(interactionService);
        ArgumentNullException.ThrowIfNull(runtimeSelector);

        // When the runtime selector is using a private or custom SDK, it has already verified
        // that the SDK is available during InitializeAsync() (called from Program.Main).
        // We do not call sdkInstaller.CheckAsync() in this case because that method checks the
        // system PATH, which will not contain the private/custom SDK path.
        if (runtimeSelector.Mode != DotNetRuntimeMode.System)
        {
            return true;
        }

        // For the system SDK mode, verify the SDK is available on the system PATH.
        var isSdkAvailable = await sdkInstaller.CheckAsync(cancellationToken);

        if (!isSdkAvailable)
        {
            var sdkErrorMessage = string.Format(CultureInfo.InvariantCulture, ErrorStrings.MininumSdkVersionMissing, DotNetSdkInstaller.MinimumSdkVersion);
            interactionService.DisplayError(sdkErrorMessage);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Ensures that the .NET SDK is installed and available, displaying an error message if it's not.
    /// This overload checks only the system PATH and does not consider private SDK installations.
    /// </summary>
    /// <param name="sdkInstaller">The SDK installer service.</param>
    /// <param name="interactionService">The interaction service for user communication.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the SDK is available, false if it's missing.</returns>
    public static async Task<bool> EnsureSdkInstalledAsync(
        IDotNetSdkInstaller sdkInstaller,
        IInteractionService interactionService,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sdkInstaller);
        ArgumentNullException.ThrowIfNull(interactionService);

        var isSdkAvailable = await sdkInstaller.CheckAsync(cancellationToken);

        if (!isSdkAvailable)
        {
            var sdkErrorMessage = string.Format(CultureInfo.InvariantCulture, ErrorStrings.MininumSdkVersionMissing, DotNetSdkInstaller.MinimumSdkVersion);
            interactionService.DisplayError(sdkErrorMessage);
            return false;
        }

        return true;
    }
}
