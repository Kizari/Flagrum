namespace Flagrum.Experimental.Lucent;

internal class HttpResponseException(HttpResponseMessage response, string message) : Exception(message)
{
    public HttpResponseMessage Response { get; } = response;
}