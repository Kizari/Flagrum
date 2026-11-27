using Flagrum.Abstractions;
using Flagrum.Abstractions.ModManager;
using Flagrum.Experimental.Architecture;
using Microsoft.AspNetCore.Components;

namespace Flagrum.Experimental.ModManager;

/// <inheritdoc cref="ExperimentalComponentType.LaunchBarActions" />
[ExperimentalComponent(ExperimentalComponentType.LaunchBarActions)]
public partial class LaunchBarActions
{
    [CascadingParameter] private IModLibrary ModLibrary { get; set; } = null!;

    /// <summary>
    /// Launches the game with the injected DLL configured with debug information.
    /// </summary>
    private Task LaunchDebugAsync() => ModLibrary.LaunchGameAsync(true);
}