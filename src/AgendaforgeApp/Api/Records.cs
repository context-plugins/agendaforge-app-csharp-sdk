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
using AgendaforgeApp.Requests.Records;

namespace AgendaforgeApp.Api;

/// <summary>
/// Cursor-paginated lists, create actions, and batch create for contacts, sessions, and sponsors.
/// </summary>
public sealed class Records
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Records(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Contact"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a contact in the key's organization and fires the contact.added trigger. Duplicate emails are rejected with 400 VALIDATION_ERROR.
    /// </remarks>
    public Task<Contact> CreateContact(CreateContactOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/contacts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Contact>(),
            CreateContactError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create up to 100 contacts in one request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchContactsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateContactsBatchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Synchronous batch create. Each item behaves exactly like a single POST /api/v1/contacts request (same validation, same contact.added trigger). Items succeed or fail independently: the response pairs every input index with either the created contact or a typed error, so one duplicate email never fails the whole batch. For larger sets use POST /api/v1/imports/contacts.
    /// </remarks>
    public Task<BatchContactsResponse> CreateContactsBatch(CreateContactsBatchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/contacts/batch"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchContactsResponse>(),
            CreateContactsBatchError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Session"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a session on an event owned by the key's organization and fires the session.added trigger. A session must be accepted before it can be scheduled. Supply an accepted-category statusId from this event when assigning a time.
    /// </remarks>
    public Task<Session> CreateSession(CreateSessionOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/sessions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Session>(),
            CreateSessionError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a sponsor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Sponsor"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSponsorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a sponsor on an event owned by the key's organization and fires the sponsor.added trigger.
    /// </remarks>
    public Task<Sponsor> CreateSponsor(CreateSponsorOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/sponsors"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Sponsor>(),
            CreateSponsorError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List contacts (cursor-paginated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1ContactsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListContactsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the organization's contacts, newest first. Page with ?limit= (1-100, default 25) and ?cursor= (the previous response's nextCursor). The cursor is opaque; never construct one. Objects match the Contact shape emitted by webhooks and POST /api/v1/contacts.
    /// </remarks>
    public Task<ApiV1ContactsResponse> ListContacts(ListContactsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/contacts"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1ContactsResponse>(),
            ListContactsError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List an event's sessions (cursor-paginated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1SessionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSessionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists sessions on one event owned by the key's organization, newest first. eventId is required; page with ?limit= (1-100, default 25) and ?cursor=. Objects match the Session shape emitted by webhooks and POST /api/v1/sessions.
    /// </remarks>
    public Task<ApiV1SessionsResponse> ListSessions(ListSessionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/sessions"),
            [],
            [
                new Param("eventId", request.EventId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1SessionsResponse>(),
            ListSessionsError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List an event's sponsors (cursor-paginated)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1SponsorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSponsorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists sponsors on one event owned by the key's organization, newest first. eventId is required; page with ?limit= (1-100, default 25) and ?cursor=. Objects match the Sponsor shape emitted by webhooks and POST /api/v1/sponsors.
    /// </remarks>
    public Task<ApiV1SponsorsResponse> ListSponsors(ListSponsorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/sponsors"),
            [],
            [
                new Param("eventId", request.EventId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1SponsorsResponse>(),
            ListSponsorsError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);
}
