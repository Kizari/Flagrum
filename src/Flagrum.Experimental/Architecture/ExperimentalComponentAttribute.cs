using Flagrum.Abstractions;

namespace Flagrum.Experimental.Architecture;

/// <summary>
/// Maps a Razor component to a <see cref="ExperimentalComponentType" /> member
/// for use with <see cref="ExperimentalService" />.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
internal class ExperimentalComponentAttribute(ExperimentalComponentType component) : Attribute
{
    /// <summary>
    /// Member of <see cref="ExperimentalComponentType" /> that is associated with the marked type.
    /// </summary>
    public ExperimentalComponentType Component { get; } = component;
}