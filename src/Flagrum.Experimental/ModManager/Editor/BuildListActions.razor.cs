using Flagrum.Abstractions;
using Flagrum.Abstractions.Application;
using Flagrum.Abstractions.Archive;
using Flagrum.Abstractions.ModManager;
using Flagrum.Abstractions.ModManager.Instructions;
using Flagrum.Abstractions.ModManager.Project;
using Flagrum.Components.Modals;
using Flagrum.Experimental.Architecture;
using Microsoft.AspNetCore.Components;

namespace Flagrum.Experimental.ModManager.Editor;

/// <inheritdoc cref="ExperimentalComponentType.BuildListActions" />
[ExperimentalComponent(ExperimentalComponentType.BuildListActions)]
public partial class BuildListActions
{
    [Inject] private IApplication Application { get; set; } = null!;
    [Inject] private IProfileService Profile { get; set; } = null!;
    [Inject] private IAlertService Alert { get; set; } = null!;
    [Inject] private IFlagrumProjectArchiveFactory ArchiveFactory { get; set; } = null!;
    [Inject] private IModEditorInstructionGroupFactory GroupFactory { get; set; } = null!;
    [Inject] private IModBuildInstructionFactory InstructionFactory { get; set; } = null!;

    [CascadingParameter] public IModEditor Editor { get; set; } = null!;

    private EnableHookFeatureModal HookModal { get; set; } = null!;

    /// <summary>
    /// Steps the user through creating a modification that replaces a game file with a new file.
    /// </summary>
    private Task OnReplaceClicked()
    {
        Editor.OpenReplaceModal();
        return Task.CompletedTask;
    }

    /// <summary>
    /// Steps the user through creating a modification that removes an existing game file.
    /// </summary>
    private Task OnRemoveClicked()
    {
        Editor.OpenRemoveModal();
        return Task.CompletedTask;
    }

    /// <summary>
    /// Steps the user through creating a modification that enables a feature in the hook DLL while the mod is active.
    /// </summary>
    private Task OnHookFeatureClicked()
    {
        HookModal.Open();
        return Task.CompletedTask;
    }

    /// <summary>
    /// Steps the user through the process of creating a new empty archive to add to the build list.
    /// </summary>
    /// <param name="flags">Flags to apply to the new archive.</param>
    private async Task OpenNewArchiveModal(EbonyArchiveFlags flags)
    {
        var path = await Application.SaveFileAsync([FileDialogFileType.EbonyArchive], "Untitled");

        // Abort if the user did not select a file
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        // Validate the chosen file path
        if (!path.StartsWith(Profile.GameDataDirectory, StringComparison.OrdinalIgnoreCase))
        {
            Alert.Open("Error", "Invalid File Path",
                "Archives must be created within the game directory.");
            return;
        }

        // Convert to relative path
        var relativePath = path
            .Replace(Profile.GameDataDirectory + '\\', "", StringComparison.OrdinalIgnoreCase)
            .Replace('\\', '/')
            .ToLower();

        // Ensure archive is not a duplicate
        if (Editor.Mod.Archives
            .Any(e => e.RelativePath.Equals(relativePath, StringComparison.OrdinalIgnoreCase)))
        {
            Alert.Open("Warning", "Invalid Action", "You cannot add the same archive twice.");
            return;
        }

        // Make an instruction to create the new archive
        var archive = ArchiveFactory.Create(ModChangeType.Create, relativePath, flags);
        Editor.Mod.Archives.Add(archive);

        // Make an instruction group to represent the changes to the new archive
        var group = GroupFactory.Create(ModEditorInstructionGroupType.Archive,
            archive.RelativePath, archive, true);
        Editor.InstructionGroups.Add(group);

        // Mark the mod as altered and update the UI state
        await Editor.OnModChangedAsync();
    }

    /// <summary>
    /// Steps the user through to process of adding a new loose file to the mod.
    /// </summary>
    private async Task OpenLooseFileModal()
    {
        var sourceFile = await Application.OpenFileAsync([FileDialogFileType.All]);

        // Abort if the user did not select a source file
        if (string.IsNullOrEmpty(sourceFile))
        {
            return;
        }

        var defaultName = sourceFile.Split(Path.DirectorySeparatorChar).Last();
        var destinationFile = await Application.SaveFileAsync([FileDialogFileType.All], defaultName);

        // Abort if the user did not select a destination file
        if (string.IsNullOrEmpty(destinationFile))
        {
            return;
        }

        if (!destinationFile.StartsWith(Profile.GameDataDirectory, StringComparison.OrdinalIgnoreCase))
        {
            Alert.Open("Error", "Invalid File Path",
                "Loose files must be placed within the game directory.");
            return;
        }

        if (destinationFile.StartsWith(Profile.PatchDirectory, StringComparison.OrdinalIgnoreCase))
        {
            Alert.Open("Error", "Invalid File Path",
                "Loose files cannot be placed in the patch directory.");
            return;
        }

        var relativePath = destinationFile.Replace(Profile.GameDataDirectory + '\\', "",
                StringComparison.OrdinalIgnoreCase)
            .Replace('\\', '/')
            .ToLower();

        if (Editor.Mod.ContainsLooseFile(relativePath))
        {
            Alert.Open("Warning", "Invalid Action",
                "You cannot add the same file twice.");
            return;
        }

        ILooseAssetBuildInstruction file;
        if (File.Exists(destinationFile))
        {
            if (IsClientWhitelisted)
            {
                file = InstructionFactory.Create<IReplaceLooseFileBuildInstruction>();
            }
            else
            {
                Alert.Open("Error", "Invalid File Path", "This file already exists.");
                return;
            }
        }
        else
        {
            file = InstructionFactory.Create<IAddLooseFileBuildInstruction>();
        }

        file.RelativePath = relativePath;
        file.FilePath = sourceFile;

        Editor.Mod.Instructions.Add(file);
        Editor.InstructionGroups.First(g => g.Text == "Loose Files").IsExpanded = true;
        await Editor.OnModChangedAsync();
    }

    /// <summary>
    /// Adds an instruction to the mod to enable a feature in the hook DLL.
    /// </summary>
    /// <param name="feature">The hook feature to enable.</param>
    private async Task AddHookFeature(FlagrumHookFeature feature)
    {
        var instruction = InstructionFactory.Create<IEnableHookFeatureBuildInstruction>();
        instruction.Feature = feature;
        Editor.Mod.Instructions.Add(instruction);
        Editor.InstructionGroups
            .First(g => g.Text == instruction.InstructionGroupName).IsExpanded = true;

        await Editor.OnModChangedAsync();
    }

    /// <summary>
    /// Steps the user through appending a new texture to the end of a texture array file.
    /// </summary>
    private Task OpenTextureArrayReplaceModal()
    {
        Editor.OpenUriSelectModal(OnTextureArrayReplacementSelectedAsync);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Callback for when a texture array is selected to append a new texture to.
    /// </summary>
    /// <param name="uri">URI of the texture array to append to.</param>
    private async Task OnTextureArrayReplacementSelectedAsync(string uri)
    {
        // Prompt the user to select the image to append to the texture array
        var file = await Application.OpenFileAsync([FileDialogFileType.Images]);

        // Abort if the user did not select a file
        if (string.IsNullOrEmpty(file))
        {
            return;
        }

        // Create the append texture instruction
        var archive = Editor.TryAddArchiveByAsset(uri);
        var instruction = InstructionFactory.Create<IAddToPackedTextureArrayBuildInstruction>();
        instruction.Uri = uri;
        instruction.FilePath = file;
        archive.Instructions.Add(instruction);

        // Update state and close the modal
        await Editor.OnModChangedAsync();
        await Editor.CloseUriSelectModalAsync();
    }
}