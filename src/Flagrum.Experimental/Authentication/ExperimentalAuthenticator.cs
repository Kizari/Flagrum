using Flagrum.Abstractions;
using Flagrum.Abstractions.Components;
using Flagrum.Components.Modals;
using Flagrum.Experimental.Architecture;
using Flagrum.Experimental.Lucent;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;

namespace Flagrum.Experimental.Authentication;

/// <inheritdoc cref="ExperimentalComponentType.ExperimentalAuthenticator" />
[ExperimentalComponent(ExperimentalComponentType.ExperimentalAuthenticator)]
public partial class ExperimentalAuthenticator : ExperimentalComponentBase
{
    [Inject] private ILogger<ExperimentalAuthenticator> Logger { get; set; } = null!;
    [Inject] private IAlertService Alert { get; set; } = null!;

    [CascadingParameter] public IRefreshableComponent Layout { get; set; } = null!;

    /// <summary>
    /// Checks if the user has stored authentication info and verifies the authentication if so.
    /// </summary>
    protected override async Task OnInitializedAsync()
    {
        // Check if the user has persisted authentication for premium features
        if (Configuration.AuthenticationType != AuthenticationType.None || IsClientWhitelisted)
        {
            await VerifyAuthenticationAsync();
        }
    }

    /// <summary>
    /// Verifies the user's authentication status with the server.
    /// </summary>
    private async Task VerifyAuthenticationAsync()
    {
        // Check the premium status of the user
        AuthenticationStatus? status = null;

        try
        {
            status = await ((AuthenticationService)Authentication).GetAuthenticationStatusAsync();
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
            Logger.LogError(exception, "Error occurred while verifying authentication status");
            Alert.Open("Error", "Error",
                "The connection to the Flagrum service was successful, but an unknown error occurred during " +
                "the authentication process. Please try again. If this issue persists, please contact me for " +
                "assistance.");
        }
        catch (NotSupportedException exception)
        {
            Logger.LogError(exception, "Error occurred while verifying authentication status");
            Alert.Open("Error", "Error",
                "The Flagrum service responded with an unknown authentication code. " +
                "Please contact me for assistance.");
        }

        // Handle the authentication status
        switch (status)
        {
            case AuthenticationStatus.GiftTokenExpired:
                Alert.Open("Warning", "Gift Token Expired",
                    "Your Flagrum+ gift token has now expired.");
                break;
            case AuthenticationStatus.Errored:
                if (Configuration.AuthenticationType == AuthenticationType.GiftToken)
                {
                    Alert.Open("Warning", "Gift Token Authentication Failed",
                        "Something went wrong and your gift token was unable to be authenticated. " +
                        "Please restart Flagrum and try again. If this problem persists, " +
                        "please open an issue on GitHub or contact me on Discord for assistance.");
                }
                else if (Configuration.AuthenticationType == AuthenticationType.Patreon)
                {
                    Alert.Open("Warning", "Patreon Authentication Failed",
                        "Something went wrong and your Patreon account was unable to be authorised. " +
                        "Please try again. If this problem persists, " +
                        "please open an issue on GitHub or contact me on Discord or Patreon for assistance.");
                }

                break;
            case AuthenticationStatus.Gifted or AuthenticationStatus.Patron:
                // User has premium access, update the app state accordingly
                Layout.Refresh();
                break;
        }
    }
}