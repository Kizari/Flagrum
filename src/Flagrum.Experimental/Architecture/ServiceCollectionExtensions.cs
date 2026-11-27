using Flagrum.Abstractions;
using Flagrum.Abstractions.ModManager;
using Flagrum.Experimental.Administration;
using Flagrum.Experimental.Authentication;
using Flagrum.Experimental.Lucent;
using Flagrum.Experimental.ModManager.Editor;
using Microsoft.Extensions.DependencyInjection;

namespace Flagrum.Experimental.Architecture;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFlagrumExperimental(this IServiceCollection services) => services
        .AddSingleton<LucentApi>()
        .AddSingleton<IAuthenticationService, AuthenticationService>()
        .AddSingleton<IExperimentalService, ExperimentalService>()
        .AddSingleton<IModEditorModalService, ModEditorModalService>()
        .AddSingleton<WhitelistHelper>();
}