using Flagrum.Abstractions;
using Flagrum.Abstractions.Application;
using Flagrum.Abstractions.Archive;
using Flagrum.Abstractions.AssetExplorer;
using Flagrum.Abstractions.ModManager;
using Flagrum.Abstractions.ModManager.Instructions;
using Flagrum.Components.Modals;
using Flagrum.Experimental.Architecture;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace Flagrum.Experimental.ModManager.Editor;

/// <inheritdoc cref="ExperimentalComponentType.AdministrationPanel" />
[ExperimentalComponent(ExperimentalComponentType.EditorInstructionArchiveActions)]
public partial class EditorInstructionArchiveActions
{
    private EbonyArchiveFileFlags? _contextFlags;

    [Inject] private IModBuildInstructionFactory InstructionFactory { get; set; } = null!;
    [Inject] private IAlertService Alert { get; set; } = null!;
    [Inject] private IFileIndex FileIndex { get; set; } = null!;
    [Inject] private IModEditorModalService ModalService { get; set; } = null!;
    [Inject] private IApplication Application { get; set; } = null!;
    [Inject] private IStringLocalizer<EditorInstructionArchiveActions> Localizer { get; set; } = null!;

    [CascadingParameter] public IModEditor ModEditor { get; set; } = null!;
    [CascadingParameter] public IModEditorGroupRow Row { get; set; } = null!;

    /// <summary>
    /// Steps the user through adding a file to the archive represented by the current row.
    /// </summary>
    /// <returns></returns>
    private Task OpenAddFileModal() => ModalService.OpenAddFileModal(false, OnFileSelected);

    /// <summary>
    /// Steps the user through adding a loose file reference to the archive represented by the current row.
    /// </summary>
    private Task OpenAddLooseFileReferenceModal() =>
        ModalService.OpenAddFileModal(true, OnLooseFileReferenceSelected);

    /// <summary>
    /// Steps the user through adding a mod project file reference to the archive represented by the current row.
    /// </summary>
    private Task OpenSelfReferenceModal() =>
        ModalService.OpenAddSelfReferenceModal(ModEditor.Mod, Row.Group.Archive!, EbonyArchiveFileFlags.Reference);

    /// <summary>
    /// Steps the user through adding an automatically loaded mod project file reference
    /// to the archive represented by the current row.
    /// </summary>
    private Task OpenSelfAutoloadReferenceModal() =>
        ModalService.OpenAddSelfReferenceModal(ModEditor.Mod, Row.Group.Archive!,
            EbonyArchiveFileFlags.Autoload | EbonyArchiveFileFlags.Reference);

    /// <summary>
    /// Steps the user through adding a reference to the archive represented by the current row.
    /// </summary>
    private Task OpenAddReferenceModal()
    {
        _contextFlags = EbonyArchiveFileFlags.Reference;
        ModEditor.OpenUriSelectModal(OnReferenceSelected);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Steps the user through adding an automatically loaded reference to the archive represented by the current row.
    /// </summary>
    private Task OpenAddAutoloadReferenceModal()
    {
        _contextFlags = EbonyArchiveFileFlags.Autoload | EbonyArchiveFileFlags.Reference;
        ModEditor.OpenUriSelectModal(OnReferenceSelected);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Callback for when a URI is selected for a file addition.
    /// </summary>
    /// <param name="uri">The URI to associate with the new file.</param>
    /// <exception cref="InvalidOperationException">Thrown if this row is not an archive group.</exception>
    private async Task OnFileSelected(string uri)
    {
        if (Row.Group.Archive == null)
        {
            throw new InvalidOperationException("Cannot add archive instructions to a non-archive instruction group.");
        }

        if (FileIndex.Contains(uri))
        {
            Alert.Open("Warning", "URI Already in Use",
                "This URI is already used by another file in the game. Please choose another and try again.");
            return;
        }

        // Determine flags to use for the file
        var flags = Row.Group.Archive.Flags.HasFlag(EbonyArchiveFlags.HasLooseData)
            ? EbonyArchiveFileFlags.Compressed
            : EbonyArchiveFileFlags.Autoload | EbonyArchiveFileFlags.Compressed;

        // Prompt the user to select the file that will be associated with the given URI
        var file = await Application.OpenFileAsync([FileDialogFileType.All]);

        // Abort if the user did not select a file
        if (string.IsNullOrEmpty(file))
        {
            return;
        }

        // Create the file addition instruction and add it to the archive
        var instruction = InstructionFactory.Create<IAddPackedFileBuildInstruction>();
        instruction.Uri = uri.Replace(" ", "").Replace("\r", "").Replace("\n", "").ToLower();
        instruction.FilePath = file;
        instruction.Flags = flags;
        Row.Group.Archive.Instructions.Add(instruction);
        await ModEditor.OnModChangedAsync();
    }

    /// <summary>
    /// Callback for when a loose file reference is selected.
    /// </summary>
    /// <param name="uri">URI of the file to reference.</param>
    /// <exception cref="InvalidOperationException">Thrown if this row is not an archive group.</exception>
    private async Task OnLooseFileReferenceSelected(string uri)
    {
        if (Row.Group.Archive == null)
        {
            throw new InvalidOperationException("Cannot add archive instructions to a non-archive instruction group.");
        }

        // Create the reference instruction and add it the archive
        var instruction = InstructionFactory.Create<IAddReferenceBuildInstruction>();
        instruction.Uri = uri.Replace(" ", "").Replace("\r", "").Replace("\n", "").ToLower();
        instruction.Flags = EbonyArchiveFileFlags.Reference;
        Row.Group.Archive.Instructions.Add(instruction);

        await ModEditor.OnModChangedAsync();
    }

    /// <summary>
    /// Callback for when a reference is selected from the URI selection modal.
    /// </summary>
    /// <param name="uri">The URI of the asset to reference.</param>
    private async Task OnReferenceSelected(string uri)
    {
        if (Row.Group.Archive == null)
        {
            throw new InvalidOperationException("Cannot add archive instructions to a non-archive instruction group.");
        }

        if (_contextFlags == null)
        {
            throw new InvalidOperationException("Must set _contextFlags before opening the reference selection modal.");
        }

        // Get the archive that contains the asset and convert it to a reference URI
        var earcPath = FileIndex.GetArchiveRelativePathByUri(uri);
        var referenceUri = "data://" + earcPath.ToLower().Replace('\\', '/').Replace(".earc", ".ebex@");

        // Ensure no duplicate references
        if (Row.Group.Archive!.Instructions.Any(f => f.Uri == referenceUri))
        {
            await ModEditor.CloseUriSelectModalAsync();
            await InvokeAsync(() =>
            {
                Alert.Open("Warning", "File Already Referenced",
                    "This archive already contains a reference to the file you have selected. This is likely " +
                    "due to referencing another file in the same archive.");
            });
        }
        else
        {
            // Create the reference instruction
            var instruction = InstructionFactory.Create<IAddReferenceBuildInstruction>();
            instruction.Uri = referenceUri;
            instruction.Flags = _contextFlags.Value;
            Row.Group.Archive!.Instructions.Add(instruction);

            // Update state and close the modal
            await ModEditor.OnModChangedAsync();
            await ModEditor.CloseUriSelectModalAsync();
        }

        // Clear context state to avoid invalid state on later calls
        _contextFlags = null;
    }
}