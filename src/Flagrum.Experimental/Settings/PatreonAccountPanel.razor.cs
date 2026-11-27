using System.Diagnostics;
using System.Text;
using Flagrum.Abstractions;
using Flagrum.Abstractions.Components;
using Flagrum.Components;
using Flagrum.Components.Modals;
using Flagrum.Experimental.Architecture;
using Flagrum.Experimental.Authentication;
using Flagrum.Experimental.Lucent;
using Flagrum.Experimental.Settings.Data.Patreon;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Timer = System.Timers.Timer;

namespace Flagrum.Experimental.Settings;

/// <inheritdoc cref="ExperimentalComponentType.PatreonAccountPanel" />
[ExperimentalComponent(ExperimentalComponentType.PatreonAccountPanel)]
public partial class PatreonAccountPanel : ComponentBase
{
    private int _giftTokenClickCount;

    [Inject] private IAuthenticationService Authentication { get; set; } = null!;
    [Inject] private IStringLocalizer<PatreonAccountPanel> Localizer { get; set; } = null!;
    [Inject] private ILogger<PatreonAccountPanel> Logger { get; set; } = null!;
    [Inject] private IAlertService Alert { get; set; } = null!;
    [Inject] private IProfileService Profile { get; set; } = null!;
    [Inject] private LucentApi Api { get; set; } = null!;
    [Inject] private ComponentStateService ComponentState { get; set; } = null!;
    [Inject] private IConfiguration Configuration { get; set; } = null!;
    [Inject] private INavigationManager Navigation { get; set; } = null!;

    [CascadingParameter] public ILoadingComponent SettingsPage { get; set; } = null!;

    /// <summary>
    /// Prompt to confirm that the user wishes to unlink their Patreon account.
    /// </summary>
    private PromptModal PatreonPrompt { get; set; } = null!;

    /// <summary>
    /// Modal for registering gift tokens with Flagrum.
    /// </summary>
    private GiftTokenModal GiftTokenModal { get; set; } = null!;

    /// <summary>
    /// Timer for gift token click secret.
    /// See <see cref="OnGiftTokenClicked" />.
    /// </summary>
    private Timer Timer { get; } = new(TimeSpan.FromSeconds(2));

    /// <summary>
    /// Initializes <see cref="Timer" />.
    /// </summary>
    protected override void OnInitialized()
    {
        // Resets the gift token click count and stops the timer
        Timer.Elapsed += (_, _) =>
        {
            _giftTokenClickCount = 0;
            Timer.Stop();
        };
    }

    /// <summary>
    /// Links the user's Patreon account to their Flagrum installation.
    /// </summary>
    private void LinkPatreonAccount()
    {
        var state = $"{{ \"Caller\": 1, \"ClientId\": \"{Configuration.LucentClientId:D}\" }}";

        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(state));
        var url = "https://www.patreon.com/oauth2/authorize?response_type=code" +
                  $"&client_id={PatreonConstants.ClientId}" +
                  $"&redirect_uri={LucentApi.BaseUrl}/api/Patreon/RegisterPatreonAccount" +
                  $"&state={base64}";

        Process.Start(new ProcessStartInfo(url)
        {
            UseShellExecute = true
        });

        Navigation.NavigateTo("/patreon/wait");
    }

    /// <summary>
    /// Opens the confirmation prompt for unlinking the user's Patreon account,
    /// which will unlink the account if the user confirms.
    /// </summary>
    private void ConfirmUnlinkPatreonAccount()
    {
        PatreonPrompt.Open();
    }

    /// <summary>
    /// Unlinks the user's Patreon account from their Flagrum installation.
    /// </summary>
    private async Task UnlinkPatreon()
    {
        SettingsPage.SetLoading("Unlinking Patreon Account");

        try
        {
            await Api.DeregisterPatreonAccountAsync();
            Profile.SetPatreonToken(null, null, default);
            ((AuthenticationService)Authentication).SetAuthenticationStatus(AuthenticationStatus.Unauthenticated);
        }
        catch (HttpRequestException)
        {
            Alert.Open("Error", "Error",
                "The Flagrum service could not be reached. Please ensure you have an active internet " +
                "connection and try again.");
        }
        catch (TaskCanceledException)
        {
            Alert.Open("Error", "Error",
                "The connection to the Flagrum service timed out. If you have an active internet connection, " +
                "the Flagrum service may be down due to heavy traffic or maintenance. If this problem persists, " +
                "please contact me for assistance.");
        }
        catch (HttpResponseException exception)
        {
            Logger.LogError(exception, "Error occurred while unlinking Patreon account");
            Alert.Open("Error", "Error",
                "The connection to the Flagrum service was successful, but an unknown error occurred during " +
                "the unlinking process. Please try again. If this issue persists, please contact me for " +
                "assistance.");
        }

        SettingsPage.ClearLoading();
        ComponentState.RefreshLayout();
    }

    /// <summary>
    /// Handles the click "secret" for accessing the gift token modal.
    /// Ensures that the premium light is clicked 5 times in succession before opening the modal.
    /// Counter is reset by the timer after 2 seconds elapses without any clicks.
    /// </summary>
    private void OnGiftTokenClicked()
    {
        Timer.Stop();
        _giftTokenClickCount++;
        if (_giftTokenClickCount >= 5)
        {
            GiftTokenModal.Open();
            _giftTokenClickCount = 0;
        }
        else
        {
            Timer.Start();
        }
    }
}