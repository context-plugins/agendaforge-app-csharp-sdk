using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AgendaforgeApp.Core;
using AgendaforgeApp.Core.Authentication;
using AgendaforgeApp.Core.Exceptions;
using AgendaforgeApp.Core.Models;
using AgendaforgeApp.Core.Request;
using AgendaforgeApp.Core.Response;
using AgendaforgeApp.Errors;
using AgendaforgeApp.Models;
using AgendaforgeApp.Models.AnyOf;
using AgendaforgeApp.Requests.Jobs;

namespace AgendaforgeApp.Api;

/// <summary>
/// Async work: 202 Accepted imports and the pollable job resource.
/// </summary>
public sealed class Jobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Jobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Poll an async job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1JobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the current status and result counters of a job created by POST /api/v1/imports/contacts or POST /api/v1/imports/tickets. A contacts_import job needs a key with public_api; a tickets_import job needs a key with tickets:import. Jobs are retained for 7 days; unknown, expired, and cross-organization ids all answer 404. Poll with backoff (a 1,000-item import typically completes within a minute).
    /// </remarks>
    public Task<ApiV1JobsResponse> GetJob(GetJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/jobs/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1JobsResponse>(),
            GetJobError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey, _auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Import up to 1,000 contacts asynchronously
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ImportJobAccepted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ImportContactsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Async job pattern: accepts the items, returns 202 Accepted immediately with a job id and statusUrl (also sent as the Location header), and processes the import in the background. Poll GET /api/v1/jobs/{id} until status is completed or failed; the job result carries created/failed counts and up to 50 per-item errors. Items behave exactly like single POST /api/v1/contacts requests.
    /// </remarks>
    public Task<ImportJobAccepted> ImportContacts(ImportContactsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/imports/contacts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ImportJobAccepted>(),
            ImportContactsError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add, update, or cancel up to 1,000 imported tickets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TicketsImportJob"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ImportTicketsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends ticket rows from your own ticketing system to one event, with the same rules as a file import in the app. Requires the tickets:import scope (public_api alone is not enough). Each row is matched by reference: a new reference creates a ticket and needs a name (name, or firstName and lastName) and a ticketType; a reference that already exists may carry only what changed. Rows not in the request are left alone. The event must be activated and set up for imported tickets, and only one import runs per event at a time. Up to 100 tickets are applied inside the request and answer 200 with the job already completed; 101 to 1,000 tickets answer 202 Accepted with a statusUrl (also sent as the Location header) to poll at GET /api/v1/jobs/{id}. Rows fail independently: a row problem counts toward result.failed and is listed in result.errors (first 50) without stopping the other rows. Whole-request problems (an unreadable body, a bad field type, duplicate or too-short scanKey values, more than 50 ticket types) answer 400 and nothing is imported. Besides the per-key limit, each event accepts 12 ticket import requests per minute. With an Idempotency-Key, a repeat of the same request returns the original response (status, body, and Location) with Idempotent-Replay: true, not current progress; poll statusUrl for that.
    /// </remarks>
    public Task<TicketsImportJob> ImportTickets(ImportTicketsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/imports/tickets"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TicketsImportJob>(),
            ImportTicketsError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);
}
