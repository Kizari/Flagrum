using Flagrum.Abstractions;
using Flagrum.Abstractions.ModManager;
using Flagrum.Experimental.Architecture;
using Microsoft.AspNetCore.Components;

namespace Flagrum.Experimental.ModManager.Editor;

/// <inheritdoc cref="ExperimentalComponentType.ModEditorModals" />
[ExperimentalComponent(ExperimentalComponentType.ModEditorModals)]
public partial class ModEditorModals
{
    [Inject] private IModEditorModalService ModalService { get; set; } = null!;

    private AddSelfReferenceModal AddSelfReferenceModal
    {
        get;
        set
        {
            field = value;
            ((ModEditorModalService)ModalService).AddSelfReferenceModal = value;
        }
    } = null!;

    private AddFileModal AddFileModal
    {
        get;
        set
        {
            field = value;
            ((ModEditorModalService)ModalService).AddFileModal = value;
        }
    } = null!;

    /// <summary>
    /// Registers the modals with <see cref="ModEditorModalService" />.
    /// </summary>
    protected override void OnInitialized()
    {
        var modalService = (ModEditorModalService)ModalService;
        modalService.AddSelfReferenceModal = AddSelfReferenceModal;
        modalService.AddFileModal = AddFileModal;
    }
}