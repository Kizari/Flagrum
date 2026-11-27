using Flagrum.Abstractions;
using Flagrum.Components;
using Flagrum.Experimental.Architecture;
using Microsoft.AspNetCore.Components;

namespace Flagrum.Experimental.Settings;

/// <inheritdoc cref="ExperimentalComponentType.ExperimentalSettingsPanel" />
[ExperimentalComponent(ExperimentalComponentType.ExperimentalSettingsPanel)]
public partial class PremiumSettingsPanel
{
    [Inject] private IConfiguration Configuration { get; set; } = null!;
    [Inject] private IApplication Application { get; set; } = null!;
    [Inject] private ComponentStateService ComponentState { get; set; } = null!;

    /// <summary>
    /// Whether to hide the Patreon button from the application title bar.
    /// </summary>
    private bool HidePatreonToggle { get; set; }

    /// <summary>
    /// Whether to hide the Lucent ad from the sidebar.
    /// </summary>
    private bool HideLucentToggle { get; set; }

    /// <summary>
    /// Initializes state for the component.
    /// </summary>
    protected override void OnInitialized()
    {
        HidePatreonToggle = Configuration.Get<bool>(StateKey.HidePatreonButton);
        HideLucentToggle = Configuration.Get<bool>(StateKey.HideLucentTab);
    }

    /// <summary>
    /// Toggles visibility of the Patreon button in the application title bar.
    /// </summary>
    private void TogglePatreon(bool shouldHide)
    {
        HidePatreonToggle = shouldHide;
        Configuration.Set(StateKey.HidePatreonButton, shouldHide);
        Application.RefreshPatreonButton();
    }

    /// <summary>
    /// Toggles visibility of the Lucent ad in the application sidebar.
    /// </summary>
    private void ToggleLucent(bool shouldHide)
    {
        HideLucentToggle = shouldHide;
        Configuration.Set(StateKey.HideLucentTab, shouldHide);
        ComponentState.RefreshMenu();
    }
}