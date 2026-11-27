using System.Net.Http.Json;
using Flagrum.Abstractions;
using Flagrum.Experimental.Settings.Data.Gift;
using Flagrum.Experimental.Settings.Data.Patreon;

namespace Flagrum.Experimental.Lucent;

internal class LucentApi(IConfiguration configuration)
{
    /// <summary>
    /// The base URL for all Lucent API endpoints.
    /// </summary>
    public const string BaseUrl = "https://lucentxv.azurewebsites.net";

    /// <summary>
    /// Gets the status of the gift token registration for this Flagrum installation.
    /// </summary>
    /// <returns>The status of the gift token.</returns>
    /// <exception cref="HttpRequestException">
    /// The request failed due to an underlying issue such as network connectivity,
    /// DNS failure, server certificate validation or timeout.
    /// </exception>
    /// <exception cref="TaskCanceledException">The request failed due to timeout.</exception>
    /// <exception cref="HttpResponseException">
    /// The request was successful, but did not contain a success status code.
    /// </exception>
    public async Task<GiftTokenStatus?> GetGiftTokenStatusAsync()
    {
        var response = await Get<GetGiftTokenStatusResponse>(
            $"/api/GiftToken/GetGiftTokenStatus/{configuration.ClientId}");
        return response?.Status;
    }

    /// <summary>
    /// Gets the status of the Patreon registration for this Flagrum installation.
    /// </summary>
    /// <returns>The status of the Patreon registration.</returns>
    /// <exception cref="HttpRequestException">
    /// The request failed due to an underlying issue such as network connectivity,
    /// DNS failure, server certificate validation or timeout.
    /// </exception>
    /// <exception cref="TaskCanceledException">The request failed due to timeout.</exception>
    /// <exception cref="HttpResponseException">
    /// The request was successful, but did not contain a success status code.
    /// </exception>
    public Task<GetPatronStatusResponse> GetPatronStatusAsync() =>
        Get<GetPatronStatusResponse>($"/api/Patreon/GetPatronStatus/{configuration.LucentClientId}");

    /// <summary>
    /// Registers a gift token to this installation of Flagrum.
    /// </summary>
    /// <param name="token">The gift token to register.</param>
    /// <returns>The status of the registration.</returns>
    /// <exception cref="HttpRequestException">
    /// The request failed due to an underlying issue such as network connectivity,
    /// DNS failure, server certificate validation or timeout.
    /// </exception>
    /// <exception cref="TaskCanceledException">The request failed due to timeout.</exception>
    /// <exception cref="HttpResponseException">
    /// The request was successful, but did not contain a success status code.
    /// </exception>
    public async Task<RegisterGiftTokenStatus> RegisterGiftTokenAsync(Guid token)
    {
        var response = await Post<RegisterGiftTokenRequest, RegisterGiftTokenResponse>(
            "/api/GiftToken/RegisterGiftToken", new RegisterGiftTokenRequest
            {
                ClientId = configuration.ClientId,
                Token = token,
                Caller = 1 // Flagrum
            });

        return response.Status;
    }

    /// <summary>
    /// Registers a Patreon account with this installation of Flagrum.
    /// </summary>
    /// <param name="token">The one-time code from the Patreon OAuth API.</param>
    /// <returns>The status of the registration.</returns>
    /// <exception cref="HttpRequestException">
    /// The request failed due to an underlying issue such as network connectivity,
    /// DNS failure, server certificate validation or timeout.
    /// </exception>
    /// <exception cref="TaskCanceledException">The request failed due to timeout.</exception>
    /// <exception cref="HttpResponseException">
    /// The request was successful, but did not contain a success status code.
    /// </exception>
    public Task DeregisterPatreonAccountAsync() =>
        Get($"/api/Patreon/DeregisterPatreonAccount/{configuration.LucentClientId}");

    /// <summary>
    /// Gets a list of all gift tokens in the Lucent DB.
    /// </summary>
    public async Task<List<GiftTokenRecord>> GetAllGiftTokens()
    {
        var response = await Get<List<GiftTokenRecord>>("/api/GiftToken/All");
        return response;
    }

    /// <summary>
    /// Generates a new gift token.
    /// </summary>
    /// <param name="durationDays">The number of days that the gift token will grant access for.</param>
    /// <param name="note">The text to note against this gift token to identify its purpose.</param>
    /// <param name="access">The access this gift token will grant.</param>
    /// <returns>The newly generated gift token.</returns>
    public async Task<Guid> CreateGiftToken(int durationDays, string note, GiftTokenAccessFlags access)
    {
        var response = await Post<CreateGiftTokenRequest, ApiResponse<Guid>>("/api/GiftToken/CreateGiftToken",
            new CreateGiftTokenRequest
            {
                DurationDays = durationDays,
                Note = note,
                Access = access
            });

        return response!.Value;
    }

    /// <summary>
    /// Deletes an existing gift token from the Lucent server.
    /// </summary>
    /// <param name="token">The gift token to revoke.</param>
    public Task DeleteGiftToken(Guid token) => Get<ApiResponse<bool>>($"/api/GiftToken/Delete/{token}");

    /// <summary>
    /// Sends a GET request to the Lucent API.
    /// </summary>
    /// <param name="relativeUrl">The relative URL of the endpoint to send the request to.</param>
    /// <returns>The response from the API.</returns>
    /// <exception cref="HttpRequestException">
    /// The request failed due to an underlying issue such as network connectivity,
    /// DNS failure, server certificate validation or timeout.
    /// </exception>
    /// <exception cref="TaskCanceledException">The request failed due to timeout.</exception>
    /// <exception cref="HttpResponseException">
    /// The request was successful, but did not contain a success status code.
    /// </exception>
    private async Task Get(string relativeUrl)
    {
        using var client = CreateHttpClient();

        var response = await client.GetAsync(relativeUrl);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpResponseException(response, $"Unexpected HTTP response {response.StatusCode}.");
        }
    }

    /// <summary>
    /// Sends a GET request to the Lucent API.
    /// </summary>
    /// <param name="relativeUrl">The relative URL of the endpoint to send the request to.</param>
    /// <typeparam name="TResponse">The type of the response the endpoint will return.</typeparam>
    /// <returns>The response from the API.</returns>
    /// <exception cref="HttpRequestException">
    /// The request failed due to an underlying issue such as network connectivity,
    /// DNS failure, server certificate validation or timeout.
    /// </exception>
    /// <exception cref="TaskCanceledException">The request failed due to timeout.</exception>
    /// <exception cref="HttpResponseException">
    /// The request was successful, but did not contain a success status code.
    /// </exception>
    private async Task<TResponse> Get<TResponse>(string relativeUrl)
    {
        using var client = CreateHttpClient();

        var response = await client.GetAsync(relativeUrl);
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<TResponse>();

            return result!;
        }

        throw new HttpResponseException(response, $"Unexpected HTTP response {response.StatusCode}.");
    }

    /// <summary>
    /// Sends a POST request to the Lucent API.
    /// </summary>
    /// <param name="relativeUrl">The relative URL of the endpoint to send the request to.</param>
    /// <param name="data">The request body.</param>
    /// <typeparam name="TRequest">The type of the object that will be posted with the request.</typeparam>
    /// <typeparam name="TResponse">The type of the response the endpoint will return.</typeparam>
    /// <returns>The response from the API.</returns>
    /// <exception cref="HttpRequestException">
    /// The request failed due to an underlying issue such as network connectivity,
    /// DNS failure, server certificate validation or timeout.
    /// </exception>
    /// <exception cref="TaskCanceledException">The request failed due to timeout.</exception>
    /// <exception cref="HttpResponseException">
    /// The request was successful, but did not contain a success status code.
    /// </exception>
    private async Task<TResponse> Post<TRequest, TResponse>(string relativeUrl, TRequest data)
    {
        using var client = CreateHttpClient();

        var response = await client.PostAsJsonAsync(relativeUrl, data);
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<TResponse>();

            return result!;
        }

        throw new HttpResponseException(response, $"Unexpected HTTP response {response.StatusCode}.");
    }

    /// <summary>
    /// Creates a new <see cref="HttpClient" /> with the base URL set to <see cref="BaseUrl" />,
    /// and the appropriate default headers added for interfacing with the Lucent API.
    /// </summary>
    private HttpClient CreateHttpClient()
    {
        var client = new HttpClient();
        client.BaseAddress = new Uri(BaseUrl);
        client.DefaultRequestHeaders.Add("x-lucent-clientid", configuration.LucentClientId.ToString());
        return client;
    }
}