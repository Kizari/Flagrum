using Flagrum.Abstractions.ModManager;

namespace Flagrum.Abstractions;

/// <summary>
/// Represents a service that handles experimental features for the application.
/// </summary>
public interface IExperimentalService
{
    /// <summary>
    /// Whether the user is whitelisted to access extra experimental features.
    /// </summary>
    bool IsClientWhitelisted { get; }

    /// <summary>
    /// Gets the <see cref="Type" /> of an experimental component.
    /// </summary>
    /// <param name="component">
    /// <see cref="ExperimentalComponentType" /> member that represents the desired component.
    /// </param>
    /// <returns><see cref="Type" /> of the desired component.</returns>
    /// <remarks>Typically used with <c>DynamicComponent</c> to render the desired component.</remarks>
    Type? GetComponentType(ExperimentalComponentType component);

    /// <summary>
    /// Gets the type of build that the game executable for the current profile is.
    /// </summary>
    /// <returns>The game executable type.</returns>
    /// <remarks>
    /// The game executable will be hashed if a current hash is not stored in the persisted profile data.
    /// </remarks>
    GameExecutableType GetGameExecutableType();
}