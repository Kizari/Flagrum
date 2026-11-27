using Flagrum.Abstractions;
using Flagrum.Abstractions.ModManager;
using Flagrum.Experimental.Architecture;
using Microsoft.AspNetCore.Components;

namespace Flagrum.Experimental.ModManager;

/// <inheritdoc cref="ExperimentalComponentType.ModCardContextActions" />
[ExperimentalComponent(ExperimentalComponentType.ModCardContextActions)]
public partial class ModCardContextActions : ExperimentalComponentBase
{
    [Inject] private IServiceProvider Provider { get; set; } = null!;
    [Inject] private IProfileService Profile { get; set; } = null!;

    [CascadingParameter] public IModCardContextMenu ContextMenu { get; set; } = null!;

    /// <summary>
    /// Makes a copy of an existing mod in the mod manager.
    /// </summary>
    private async Task CloneMod()
    {
        var original = ContextMenu.GetContextMod();
        var guid = Guid.NewGuid();

        var project = ContextMenu.CloneProject(original);

        project.Identifier = guid;
        project.Name = $"[Clone] {original.Name}";

        var projectPath = Path.Combine(Profile.ModFilesDirectory, guid.ToString(), "project.fproj");
        var projectDir = Path.GetDirectoryName(projectPath)!;
        Directory.CreateDirectory(projectDir);
        await project.Save(projectPath);

        // TODO: Should the project files be cloned as well to prevent conflict between the original and clone?

        ContextMenu.AddProject(project);

        var thumbnailPath = Path.Combine(Profile.ModFilesDirectory, original.Identifier.ToString(), "thumbnail.jpg");
        var newThumbnailPath = Path.Combine(Profile.ModFilesDirectory, guid.ToString(), "thumbnail.jpg");
        File.Copy(thumbnailPath, newThumbnailPath);
        var webThumbnailPath = Path.Combine(Profile.ImagesDirectory, $"{guid}.jpg");
        File.Copy(thumbnailPath, webThumbnailPath);
        ContextMenu.RefreshModLibrary();
    }
}