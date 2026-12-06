using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AgendaforgeApp.Core;
using AgendaforgeApp.Core.Authentication;
using AgendaforgeApp.Core.Exceptions;
using AgendaforgeApp.Core.Request;
using AgendaforgeApp.Core.Response;
using AgendaforgeApp.Errors;
using AgendaforgeApp.Models;

namespace AgendaforgeApp.Api;

/// <summary>
/// Validate a key and identify the organization it is scoped to.
/// </summary>
public sealed class Connection
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Connection(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Validate the API key and return its organization
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1MeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Auth test / connection label. Returns the organization the key is scoped to. Use this to verify a key before configuring an integration.
    /// </remarks>
    public Task<ApiV1MeResponse> GetMe(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/me"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1MeResponse>(),
            GetMeError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);
}
