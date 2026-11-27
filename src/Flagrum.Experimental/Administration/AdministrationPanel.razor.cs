using Flagrum.Abstractions;
using Flagrum.Experimental.Architecture;
using Microsoft.AspNetCore.Components;

namespace Flagrum.Experimental.Administration;

/// <inheritdoc cref="ExperimentalComponentType.AdministrationPanel" />
[ExperimentalComponent(ExperimentalComponentType.AdministrationPanel)]
public partial class AdministrationPanel
{
    [Inject] private INavigationManager Navigation { get; set; } = null!;

    /// <summary>
    /// Navigates to the gift token management page.
    /// </summary>
    private void ManageGiftTokensClicked() => Navigation.NavigateTo("/gift-tokens");
}