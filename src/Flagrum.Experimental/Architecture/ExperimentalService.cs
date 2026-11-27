using System.Reflection;
using System.Security.Cryptography;
using Flagrum.Abstractions;
using Flagrum.Abstractions.ModManager;
using Flagrum.Experimental.Administration;

namespace Flagrum.Experimental.Architecture;

/// <inheritdoc />
internal class ExperimentalService(IConfiguration configuration, IProfileService profile, WhitelistHelper whitelist)
    : IExperimentalService
{
    /// <summary>
    /// Known hashes for executables that are compatible with the injected DLL.
    /// </summary>
    private static readonly Dictionary<string, GameExecutableType> GameExecutableHashes = new()
    {
        {"5b6209e2f153848d54a3c99abefd484360db3b2798e9fb2b8f4f7dd7c5965eb1", GameExecutableType.Debug},   // Debug1
        {"6715fc911fca0663b9cfed4da4e420d1ecefeb399d2f9873a9af7afa83c2c3f3", GameExecutableType.Debug},   // Debug2
        {"2ce756266bddec3bd97bcff57ec9ff59d2ffaacf2276ce73852c30dd791c8cbe", GameExecutableType.Debug},   // Debug3
        {"78d29c1cbce8b94bf1e0fa2b67053a24521a8c49b763d487c1da29f63dca0c8c", GameExecutableType.Release}, // Steam
        {"0c72602fbd3b246de44e0488badc76b722cdfd99478e2edfc0c54d3eee0179e6", GameExecutableType.Release}  // Ansel patch
    };

    /// <inheritdoc />
    public Type? GetComponentType(ExperimentalComponentType component) => Assembly
        .GetAssembly(typeof(ExperimentalService))!
        .GetTypes()
        .FirstOrDefault(t => t.GetCustomAttribute<ExperimentalComponentAttribute>()?.Component == component);

    /// <inheritdoc />
    public bool IsClientWhitelisted => whitelist.IsClientAllowed();

    /// <inheritdoc />
    public GameExecutableType GetGameExecutableType()
    {
        var hash = profile.Current.GameExeHash;

        // Ensure the exe hash for this profile is up-to-date
        if (hash == null
            || File.GetLastWriteTimeUtc(profile.Current.GamePath).Ticks != profile.Current.GameExeHashTime)
        {
            using var stream = new FileStream(profile.Current.GamePath, FileMode.Open, FileAccess.Read);
            hash = string.Join("", SHA256.HashData(stream).Select(b => b.ToString("x2")));
            profile.Current.GameExeHash = hash;
            profile.Current.GameExeHashTime = File.GetLastWriteTimeUtc(profile.Current.GamePath).Ticks;
        }

        if (!GameExecutableHashes.TryGetValue(hash, out var type))
        {
            return GameExecutableType.Unknown;
        }

        // Debug is only allowed for whitelisted clients as many mods don't work with the debug build
        // we don't want users to report bugs to mod creators because they use an unsupported build
        if (type == GameExecutableType.Debug && !IsClientWhitelisted)
        {
            return GameExecutableType.Unknown;
        }

        return type;
    }
}