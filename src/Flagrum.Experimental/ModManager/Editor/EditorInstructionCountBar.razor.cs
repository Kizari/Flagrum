using Flagrum.Abstractions;
using Flagrum.Abstractions.ModManager;
using Flagrum.Experimental.Architecture;
using Microsoft.AspNetCore.Components;

namespace Flagrum.Experimental.ModManager.Editor;

/// <inheritdoc cref="ExperimentalComponentType.EditorInstructionCountBar" />
[ExperimentalComponent(ExperimentalComponentType.EditorInstructionCountBar)]
public partial class EditorInstructionCountBar
{
    [CascadingParameter] public IModEditor Editor { get; set; } = null!;
}