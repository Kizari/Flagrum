using Flagrum.Abstractions.AssetExplorer;
using Microsoft.AspNetCore.Components;

namespace Flagrum.Application;

public partial class App
{
    [Inject] private IFileIndex FileIndex { get; set; } = null!;

    protected override void OnInitialized()
    {
        // Ensure app state is updated when file indexing begins/ends
        FileIndex.OnIsRegeneratingChanged += _ => InvokeAsync(StateHasChanged);
    }
}