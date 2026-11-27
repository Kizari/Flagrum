using System.Diagnostics;
using Flagrum.Abstractions;
using Flagrum.Abstractions.ModManager;
using Flagrum.Abstractions.ModManager.Instructions;
using Flagrum.Experimental.Architecture;
using Microsoft.AspNetCore.Components;

namespace Flagrum.Experimental.ModManager.Editor;

/// <inheritdoc cref="ExperimentalComponentType.ProjectActions" />
[ExperimentalComponent(ExperimentalComponentType.ProjectActions)]
public partial class ProjectActions
{
    [Inject] private IApplication Application { get; set; } = null!;
    [Inject] private IProfileService Profile { get; set; } = null!;

    [CascadingParameter] public IModEditor Editor { get; set; } = null!;

    /// <summary>
    /// Forces the operating system to open the mod project folder in the file explorer.
    /// </summary>
    private void OpenProjectFolder()
    {
        var uri = Path.Combine(Profile.ModFilesDirectory, Editor.Mod.Identifier.ToString());
        Process.Start(new ProcessStartInfo(uri) {UseShellExecute = true});
    }

    /// <summary>
    /// Prompts the user to select an output folder, then copies all project files from the active
    /// project in a structure determined by the asset URIs.
    /// </summary>
    private async Task CopyProjectFiles()
    {
        var baseDirectory = await Application.OpenDirectoryAsync();

        // Abort if user did not select a directory
        if (string.IsNullOrEmpty(baseDirectory))
        {
            return;
        }

        foreach (var instruction in Editor.Mod.AllInstructions
                     .Where(i => i is ILooseAssetBuildInstruction or IPackedAssetBuildInstruction))
        {
            // Get paths from instructions
            var (relativePath, filePath) = instruction switch
            {
                ILooseAssetBuildInstruction loose => (loose.RelativePath, loose.FilePath),
                IPackedAssetBuildInstruction packed => (packed.Uri[(packed.Uri.IndexOf(':') + 3)..],
                    packed.FilePath)
            };

            // Calculate new paths and copy file to destination
            var extension = Path.GetExtension(filePath);
            var partialPath = RemoveExtensionFromFileName(relativePath) + extension;
            var path = Path.Combine(baseDirectory, partialPath)
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);

            // Ensure directory exists for the file
            var directory = Path.GetDirectoryName(path)!;
            Directory.CreateDirectory(directory);

            File.Copy(filePath, path);

            // Update path in build instruction
            if (instruction is ILooseAssetBuildInstruction looseAsset)
            {
                looseAsset.FilePath = path;
            }
            else if (instruction is IPackedAssetBuildInstruction packedAsset)
            {
                packedAsset.FilePath = path;
            }
        }

        await Editor.OnModChangedAsync();
    }

    /// <summary>
    /// Removes the file extension from a file name or path.
    /// </summary>
    private static string RemoveExtensionFromFileName(string fileName)
    {
        var tokens = fileName.Split('.');
        var extension = string.Join('.', tokens[^1..]).Trim();
        return fileName.Replace("." + extension, "");
    }
}