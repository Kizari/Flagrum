using Flagrum.Abstractions;
using Flagrum.Abstractions.Application;
using Flagrum.Abstractions.Archive;
using Flagrum.Abstractions.ModManager;
using Flagrum.Abstractions.ModManager.Instructions;
using Flagrum.Abstractions.Utilities;
using Flagrum.Experimental.Architecture;
using Microsoft.AspNetCore.Components;

namespace Flagrum.Experimental.ModManager.Editor;

/// <inheritdoc cref="ExperimentalComponentType.EditorInstructionPackedAssetActions" />
[ExperimentalComponent(ExperimentalComponentType.EditorInstructionPackedAssetActions)]
public partial class EditorInstructionPackedAssetActions
{
    [Inject] private IApplication Application { get; set; } = null!;
    [Inject] private IFlagrumModFragmentFactory FragmentFactory { get; set; } = null!;
    [Inject] private IUriHelper UriHelper { get; set; } = null!;

    [CascadingParameter] public IModEditorInstructionRow Row { get; set; } = null!;

    /// <summary>
    /// Exports data from an <see cref="IFlagrumModFragment" />
    /// that is referenced in an <see cref="IPackedAssetBuildInstruction" />.
    /// </summary>
    /// <param name="instruction">The instruction to export FFG data from.</param>
    private async Task Export(IPackedAssetBuildInstruction instruction)
    {
        var fileName = UriHelper.ReplaceFileNameExtensionWithTrueExtension(instruction.Uri.Split('/').Last());
        var path = await Application.SaveFileAsync([FileDialogFileType.All], fileName);

        // Abort if the user did not select a file
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        var fragment = FragmentFactory.Create(instruction.FilePath);
        await File.WriteAllBytesAsync(path, fragment.GetReadableData());
    }
}