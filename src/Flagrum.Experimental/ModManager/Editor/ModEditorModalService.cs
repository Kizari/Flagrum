using Flagrum.Abstractions.Archive;
using Flagrum.Abstractions.ModManager;
using Flagrum.Abstractions.ModManager.Project;

namespace Flagrum.Experimental.ModManager.Editor;

/// <inheritdoc />
internal class ModEditorModalService : IModEditorModalService
{
    public AddFileModal? AddFileModal { get; set; }
    public AddSelfReferenceModal? AddSelfReferenceModal { get; set; }

    /// <inheritdoc />
    public Task OpenAddFileModal(bool isReference, Func<string, Task> onUriSet)
    {
        if (AddFileModal == null)
        {
            throw new InvalidOperationException(
                $"Cannot open {nameof(AddFileModal)} as it has not yet been assigned. " +
                $"Has the {nameof(ModEditorModals)} component been added to the markup?");
        }

        AddFileModal.Open(isReference, onUriSet);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task OpenAddSelfReferenceModal(
        IFlagrumProject project,
        IFlagrumProjectArchive archive,
        EbonyArchiveFileFlags flags)
    {
        if (AddSelfReferenceModal == null)
        {
            throw new InvalidOperationException(
                $"Cannot open {nameof(AddSelfReferenceModal)} as it has not yet been assigned. " +
                $"Has the {nameof(ModEditorModals)} component been added to the markup?");
        }

        AddSelfReferenceModal.Open(project, archive, flags);
        return Task.CompletedTask;
    }
}