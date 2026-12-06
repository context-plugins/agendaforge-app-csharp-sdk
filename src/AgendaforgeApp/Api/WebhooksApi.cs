using System;
using System.Collections.Generic;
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
using AgendaforgeApp.Requests.WebhooksApi;

namespace AgendaforgeApp.Api;

/// <summary>
/// REST Hook subscriptions for trigger events, plus sample records for field mapping.
/// </summary>
public sealed class WebhooksApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WebhooksApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Pull sample records for a trigger event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ApiV1TriggersSampleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTriggerSampleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns recent records for field mapping in integration builders. Each object matches the payload field of a live webhook delivery exactly; the delivery additionally wraps it in an { event, timestamp, payload } envelope. May be an empty array for a new organization.
    /// </remarks>
    public Task<IReadOnlyList<ApiV1TriggersSampleResponse>> GetTriggerSample(GetTriggerSampleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/triggers/{event}/sample"),
            [new TemplateParam("event", request.Event)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ApiV1TriggersSampleResponse>>(),
            GetTriggerSampleError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Subscribe a target URL to a trigger event (REST Hook)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1HooksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SubscribeHookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Re-subscribing the same URL and event is a no-op that returns the existing subscription id. Each delivery POSTs an envelope of the form { event, timestamp, payload }, where payload is the resource object; map payload.* rather than the top level. Deliveries are retried up to 3 times and carry an X-Webhook-Signature header (HMAC-SHA256 of the raw request body, keyed with the endpoint signing secret). This endpoint does not return that secret, so a subscription made here cannot be verified; use a long, unguessable target URL over HTTPS. Webhooks added in the AgendaForge app show their secret once, at creation.
    /// </remarks>
    public Task<ApiV1HooksResponse> SubscribeHook(SubscribeHookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/hooks"),
            [],
            [new Param("source", request.Source)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1HooksResponse>(),
            SubscribeHookError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove a webhook subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1HooksResponseUnsubscribeHook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UnsubscribeHookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Idempotent: deleting an unknown or already-deleted id returns success.
    /// </remarks>
    public Task<ApiV1HooksResponseUnsubscribeHook> UnsubscribeHook(UnsubscribeHookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/hooks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1HooksResponseUnsubscribeHook>(),
            UnsubscribeHookError.Response,
            AuthScheme.Any(_auth.BearerApiKey, _auth.HeaderApiKey),
            requestOptions,
            cancellationToken);
}
