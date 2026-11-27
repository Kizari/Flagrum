using Flagrum.Abstractions.ModManager.Instructions;
using Flagrum.Application.Features.ModManager.Editor;
using Flagrum.Application.Features.ModManager.Instructions.Abstractions;
using Flagrum.Core.Utilities.Extensions;
using MemoryPack;

namespace Flagrum.Application.Features.ModManager.Instructions;

/// <summary>
/// Enables a feature within the hook DLL that Flagrum injects upon launching the game.
/// </summary>
[MemoryPackable]
public partial class EnableHookFeatureBuildInstruction : GlobalBuildInstruction, IEnableHookFeatureBuildInstruction
{
    public override string InstructionGroupName => ModEditorInstructionGroup.HookFeatures;
    public override bool ShouldShowInBuildList => Experimental.IsClientWhitelisted;
    public override string FilterableName => Feature.ToString().SpacePascalCase();

    /// <inheritdoc />
    public FlagrumHookFeature Feature { get; set; }

    public override void Apply()
    {
        // Nothing needed here as the hook features are inferred from this instruction at launch time
    }

    public override void Revert()
    {
        // Nothing needed here as the hook features are inferred from this instruction at launch time
    }
}