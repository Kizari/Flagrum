using Flagrum.Abstractions;
using Flagrum.Experimental.Administration;
using Microsoft.AspNetCore.Components;

namespace Flagrum.Experimental.Architecture;

/// <summary>
/// Base class for an experimental Razor component.
/// </summary>
public abstract class ExperimentalComponentBase : ComponentBase
{
    [Inject] protected IConfiguration Configuration { get; set; } = null!;
    [Inject] protected IAuthenticationService Authentication { get; set; } = null!;
    [Inject] internal WhitelistHelper Whitelist { get; set; } = null!;

    /// <summary>
    /// Whether the user is allowed to access experimental features.
    /// </summary>
    protected bool IsExperimentalUser => Authentication.IsAuthenticated;

    /// <summary>
    /// Whether the user is an administrator.
    /// </summary>
    protected bool IsAdministrator => Whitelist.IsAdministrator();

    /// <summary>
    /// Whether the user has been whitelisted to access extra experimental features.
    /// </summary>
    protected bool IsClientWhitelisted => Whitelist.IsClientAllowed();
}