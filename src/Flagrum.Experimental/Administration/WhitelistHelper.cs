using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Security.Cryptography;
using Flagrum.Abstractions;

namespace Flagrum.Experimental.Administration;

internal class WhitelistHelper(IProfileService profile)
{
    private readonly Assembly _assembly = typeof(WhitelistHelper).Assembly;

    /// <summary>
    /// Whether the user has been whitelisted to access extra experimental features.
    /// </summary>
    internal bool IsClientAllowed()
    {
        // Ensure the client has a private key
        if (!TryImportPrivateKey(out var privateKey))
        {
            return false;
        }

        // Sign an arbitrary message with the private key
        var message = "CLIENT_WHITELIST_CHALLENGE_MESSAGE"u8.ToArray();
        var signature = privateKey.SignData(message, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

        // Find all embedded public key files
        foreach (var publicKeyResource in _assembly.GetManifestResourceNames()
                     .Where(r => r.StartsWith("Flagrum.Premium.Resources") && r.EndsWith(".pbk")))
        {
            using var publicKey = ImportPublicKey(publicKeyResource);
            if (publicKey.VerifyData(message, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
            {
                privateKey.Dispose();
                return true;
            }
        }

        privateKey.Dispose();
        return false;
    }

    /// <summary>
    /// Whether the user is whitelisted as an administrator.
    /// </summary>
    internal bool IsAdministrator()
    {
        // Ensure the client has a private key
        if (!TryImportPrivateKey(out var privateKey))
        {
            return false;
        }

        // Sign an arbitrary message with the private key
        var message = "ADMIN_WHITELIST_CHALLENGE_MESSAGE"u8.ToArray();
        var signature = privateKey.SignData(message, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

        // Verify that the signature matches the admin key
        using var publicKey = ImportPublicKey("Flagrum.Premium.Resources.0.pbk");
        if (publicKey.VerifyData(message, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
        {
            privateKey.Dispose();
            return true;
        }

        privateKey.Dispose();
        return false;
    }

    /// <summary>
    /// Attempts to import the user's private key from the Flagrum directory.
    /// </summary>
    /// <param name="privateKey">The imported private key.</param>
    /// <returns><c>true</c> if the private key file exists and was imported, otherwise <c>false</c>.</returns>
    private bool TryImportPrivateKey([NotNullWhen(true)] out RSA? privateKey)
    {
        var path = Path.Combine(profile.FlagrumDirectory, "client.prk");

        // Ensure that the private key file exists
        if (!File.Exists(path))
        {
            privateKey = null;
            return false;
        }

        // Import the private key
        privateKey = RSA.Create();
        privateKey.ImportRSAPrivateKey(File.ReadAllBytes(path), out _);
        return true;
    }

    /// <summary>
    /// Imports a public key file from an embedded resource in this assembly.
    /// </summary>
    /// <param name="resourceName">Fully qualified name of the resource.</param>
    /// <returns>The imported public key.</returns>
    private RSA ImportPublicKey(string resourceName)
    {
        var rsa = RSA.Create();
        using var stream = _assembly.GetManifestResourceStream(resourceName)!;
        var buffer = new byte[stream.Length];
        stream.ReadExactly(buffer);
        rsa.ImportRSAPublicKey(buffer, out _);
        return rsa;
    }
}