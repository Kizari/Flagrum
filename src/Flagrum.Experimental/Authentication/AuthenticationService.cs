using Flagrum.Abstractions;
using Flagrum.Experimental.Administration;
using Flagrum.Experimental.Lucent;
using Flagrum.Experimental.Settings.Data.Gift;
using Flagrum.Experimental.Settings.Data.Patreon;

namespace Flagrum.Experimental.Authentication;

/// <summary>
/// Service that handles user authentication with the Lucent server.
/// </summary>
internal partial class AuthenticationService(
    LucentApi api,
    IConfiguration configuration,
    WhitelistHelper whitelist) : IAuthenticationService
{
    private AuthenticationStatus _status;

    /// <summary>
    /// Whether the user is registered as a paid patron of the Flagrum Patreon compaign.
    /// </summary>
    public bool IsPatron => _status == AuthenticationStatus.Patron;

    /// <summary>
    /// Whether the user is authenticated.
    /// </summary>
    /// <remarks>
    /// This will always return <see cref="AuthenticationStatus.Unauthenticated" /> until one of the methods
    /// in this class are called that will update the status, after which point it will return the authentication
    /// status of that call.
    /// </remarks>
    public bool IsAuthenticated => _status is AuthenticationStatus.Gifted or AuthenticationStatus.Patron;

    /// <summary>
    /// Manually sets the authentication status of the application.
    /// </summary>
    public void SetAuthenticationStatus(AuthenticationStatus status)
    {
        _status = status;
    }

    /// <summary>
    /// Gets the status of the user's persisted authentication.
    /// </summary>
    /// <exception cref="HttpRequestException">
    /// The request failed due to an underlying issue such as network connectivity,
    /// DNS failure, server certificate validation or timeout.
    /// </exception>
    /// <exception cref="TaskCanceledException">The request failed due to timeout.</exception>
    /// <exception cref="HttpResponseException">
    /// The request was successful, but did not contain a success status code.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// Thrown if the server returns an unknown <see cref="GiftTokenStatus" /> value.
    /// </exception>
    /// <remarks>
    /// This will only verify the authentication state remotely if it has not already been
    /// set this session. Otherwise, it will simply return the cached result.
    /// </remarks>
    public async Task<AuthenticationStatus> GetAuthenticationStatusAsync()
    {
        if (whitelist.IsClientAllowed())
        {
            _status = AuthenticationStatus.Gifted;
            return _status;
        }

        if (_status == AuthenticationStatus.Unauthenticated)
        {
            var type = configuration.AuthenticationType;
            if (type == AuthenticationType.GiftToken)
            {
                var status = await api.GetGiftTokenStatusAsync();
                switch (status)
                {
                    case GiftTokenStatus.InvalidClient:
                        configuration.AuthenticationType = AuthenticationType.None;
                        break;
                    case GiftTokenStatus.Expired:
                        configuration.AuthenticationType = AuthenticationType.None;
                        _status = AuthenticationStatus.GiftTokenExpired;
                        break;
                    case GiftTokenStatus.Valid:
                        _status = AuthenticationStatus.Gifted;
                        break;
                    case null:
                        // Don't want to store this result, or it may trigger duplicate errors
                        return AuthenticationStatus.Errored;
                    default:
                        throw new NotSupportedException($"Unknown gift token status {status}.");
                }
            }
            else if (type == AuthenticationType.Patreon)
            {
                var status = await api.GetPatronStatusAsync();
                if (status == null)
                {
                    // Don't want to store this result, or it may trigger duplicate errors
                    return AuthenticationStatus.Errored;
                }

                if (status.Status == PatronStatus.NotLinked)
                {
                    configuration.AuthenticationType = AuthenticationType.None;
                    return AuthenticationStatus.Unauthenticated;
                }

                if (status.Tiers.Count == 0)
                {
                    configuration.AuthenticationType = AuthenticationType.None;
                    _status = AuthenticationStatus.PatronNoTier;
                }
                else if (!status.Tiers.Any(t => t is PatreonTier.Tier1
                             or PatreonTier.Tier2
                             or PatreonTier.Tier3))
                {
                    configuration.AuthenticationType = AuthenticationType.None;
                    _status = AuthenticationStatus.PatronTierTooLow;
                }
                else
                {
                    configuration.AuthenticationType = AuthenticationType.Patreon;
                    _status = AuthenticationStatus.Patron;
                }
            }
        }

        return _status;
    }
}