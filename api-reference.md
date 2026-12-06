# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AgendaforgeAppClient](src/AgendaforgeApp/AgendaforgeAppClient.cs)

## Connection

> Source: [Connection](src/AgendaforgeApp/Api/Connection.cs)

<details>
<summary><code>Task&lt;ApiV1MeResponse&gt; GetMe(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Auth test / connection label. Returns the organization the key is scoped to. Use this to verify a key before configuring an integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connection.GetMe();
    // TODO: Handle 'response' of type ApiV1MeResponse
}
catch (ApiException<GetMeError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MeResponse](src/AgendaforgeApp/Models/ApiV1MeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[GetMeError](src/AgendaforgeApp/Errors/GetMeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobs

> Source: [Jobs](src/AgendaforgeApp/Api/Jobs.cs)

<details>
<summary><code>Task&lt;ApiV1JobsResponse&gt; GetJob(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current status and result counters of a job created by POST /api/v1/imports/contacts or POST /api/v1/imports/tickets. A contacts_import job needs a key with public_api; a tickets_import job needs a key with tickets:import. Jobs are retained for 7 days; unknown, expired, and cross-organization ids all answer 404. Poll with backoff (a 1,000-item import typically completes within a minute).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.GetJob(new GetJobRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ApiV1JobsResponse
}
catch (ApiException<GetJobError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobRequest](src/AgendaforgeApp/Requests/Jobs/GetJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1JobsResponse](src/AgendaforgeApp/Models/AnyOf/ApiV1JobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[GetJobError](src/AgendaforgeApp/Errors/GetJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ImportJobAccepted&gt; ImportContacts(ImportContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Async job pattern: accepts the items, returns 202 Accepted immediately with a job id and statusUrl (also sent as the Location header), and processes the import in the background. Poll GET /api/v1/jobs/{id} until status is completed or failed; the job result carries created/failed counts and up to 50 per-item errors. Items behave exactly like single POST /api/v1/contacts requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ImportContacts(new ImportContactsOperationRequest
    {
        Body = new ImportContactsRequest
        {
            Contacts = [
                new CreateContactRequest
                {
                    FirstName = "some example string",
                    LastName = "some example string",
                    Email = "user@example.com",
                },
            ],
        },
    });
    // TODO: Handle 'response' of type ImportJobAccepted
}
catch (ApiException<ImportContactsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportContactsOperationRequest](src/AgendaforgeApp/Requests/Jobs/ImportContactsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ImportJobAccepted](src/AgendaforgeApp/Models/ImportJobAccepted.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[ImportContactsError](src/AgendaforgeApp/Errors/ImportContactsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TicketsImportJob&gt; ImportTickets(ImportTicketsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends ticket rows from your own ticketing system to one event, with the same rules as a file import in the app. Requires the tickets:import scope (public_api alone is not enough). Each row is matched by reference: a new reference creates a ticket and needs a name (name, or firstName and lastName) and a ticketType; a reference that already exists may carry only what changed. Rows not in the request are left alone. The event must be activated and set up for imported tickets, and only one import runs per event at a time. Up to 100 tickets are applied inside the request and answer 200 with the job already completed; 101 to 1,000 tickets answer 202 Accepted with a statusUrl (also sent as the Location header) to poll at GET /api/v1/jobs/{id}. Rows fail independently: a row problem counts toward result.failed and is listed in result.errors (first 50) without stopping the other rows. Whole-request problems (an unreadable body, a bad field type, duplicate or too-short scanKey values, more than 50 ticket types) answer 400 and nothing is imported. Besides the per-key limit, each event accepts 12 ticket import requests per minute. With an Idempotency-Key, a repeat of the same request returns the original response (status, body, and Location) with Idempotent-Replay: true, not current progress; poll statusUrl for that.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ImportTickets(new ImportTicketsOperationRequest
    {
        Body = new ImportTicketsRequest
        {
            EventId = "k17e8m2q5n9p3r6s1t4v",
            Tickets = [
                new TicketImportRow
                {
                    Reference = "b7c1e0aa-0000-4000-8000-00000000a001",
                    Name = "Ana Okafor",
                    Email = "ana@forgelabs.example",
                    Company = "Forge Labs",
                    Title = "Head of Platform",
                    TicketType = "General",
                    Status = "valid",
                    ScanKey = "5d2f9c10-0000-4000-8000-00000000b001",
                },
            ],
        },
    });
    // TODO: Handle 'response' of type TicketsImportJob
}
catch (ApiException<ImportTicketsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportTicketsOperationRequest](src/AgendaforgeApp/Requests/Jobs/ImportTicketsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TicketsImportJob](src/AgendaforgeApp/Models/TicketsImportJob.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[ImportTicketsError](src/AgendaforgeApp/Errors/ImportTicketsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Records

> Source: [Records](src/AgendaforgeApp/Api/Records.cs)

<details>
<summary><code>Task&lt;Contact&gt; CreateContact(CreateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a contact in the key's organization and fires the contact.added trigger. Duplicate emails are rejected with 400 VALIDATION_ERROR.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.CreateContact(new CreateContactOperationRequest
    {
        Body = new CreateContactRequest
        {
            FirstName = "some example string",
            LastName = "some example string",
            Email = "user@example.com",
        },
    });
    // TODO: Handle 'response' of type Contact
}
catch (ApiException<CreateContactError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateContactOperationRequest](src/AgendaforgeApp/Requests/Records/CreateContactOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Contact](src/AgendaforgeApp/Models/Contact.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[CreateContactError](src/AgendaforgeApp/Errors/CreateContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchContactsResponse&gt; CreateContactsBatch(CreateContactsBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Synchronous batch create. Each item behaves exactly like a single POST /api/v1/contacts request (same validation, same contact.added trigger). Items succeed or fail independently: the response pairs every input index with either the created contact or a typed error, so one duplicate email never fails the whole batch. For larger sets use POST /api/v1/imports/contacts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.CreateContactsBatch(new CreateContactsBatchRequest
    {
        Body = new BatchContactsRequest
        {
            Contacts = [
                new CreateContactRequest
                {
                    FirstName = "some example string",
                    LastName = "some example string",
                    Email = "user@example.com",
                },
            ],
        },
    });
    // TODO: Handle 'response' of type BatchContactsResponse
}
catch (ApiException<CreateContactsBatchError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateContactsBatchRequest](src/AgendaforgeApp/Requests/Records/CreateContactsBatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchContactsResponse](src/AgendaforgeApp/Models/BatchContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[CreateContactsBatchError](src/AgendaforgeApp/Errors/CreateContactsBatchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Session&gt; CreateSession(CreateSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a session on an event owned by the key's organization and fires the session.added trigger. A session must be accepted before it can be scheduled. Supply an accepted-category statusId from this event when assigning a time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.CreateSession(new CreateSessionOperationRequest
    {
        Body = new CreateSessionRequest { EventId = "some example string", Title = "some example string" },
    });
    // TODO: Handle 'response' of type Session
}
catch (ApiException<CreateSessionError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSessionOperationRequest](src/AgendaforgeApp/Requests/Records/CreateSessionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Session](src/AgendaforgeApp/Models/Session.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[CreateSessionError](src/AgendaforgeApp/Errors/CreateSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Sponsor&gt; CreateSponsor(CreateSponsorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a sponsor on an event owned by the key's organization and fires the sponsor.added trigger.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.CreateSponsor(new CreateSponsorOperationRequest
    {
        Body = new CreateSponsorRequest { EventId = "some example string", Name = "some example string" },
    });
    // TODO: Handle 'response' of type Sponsor
}
catch (ApiException<CreateSponsorError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSponsorOperationRequest](src/AgendaforgeApp/Requests/Records/CreateSponsorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Sponsor](src/AgendaforgeApp/Models/Sponsor.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[CreateSponsorError](src/AgendaforgeApp/Errors/CreateSponsorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1ContactsResponse&gt; ListContacts(ListContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the organization's contacts, newest first. Page with ?limit= (1-100, default 25) and ?cursor= (the previous response's nextCursor). The cursor is opaque; never construct one. Objects match the Contact shape emitted by webhooks and POST /api/v1/contacts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.ListContacts(new ListContactsRequest());
    // TODO: Handle 'response' of type ApiV1ContactsResponse
}
catch (ApiException<ListContactsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContactsRequest](src/AgendaforgeApp/Requests/Records/ListContactsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1ContactsResponse](src/AgendaforgeApp/Models/ApiV1ContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[ListContactsError](src/AgendaforgeApp/Errors/ListContactsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1SessionsResponse&gt; ListSessions(ListSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists sessions on one event owned by the key's organization, newest first. eventId is required; page with ?limit= (1-100, default 25) and ?cursor=. Objects match the Session shape emitted by webhooks and POST /api/v1/sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.ListSessions(new ListSessionsRequest { EventId = "some example string" });
    // TODO: Handle 'response' of type ApiV1SessionsResponse
}
catch (ApiException<ListSessionsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSessionsRequest](src/AgendaforgeApp/Requests/Records/ListSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1SessionsResponse](src/AgendaforgeApp/Models/ApiV1SessionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[ListSessionsError](src/AgendaforgeApp/Errors/ListSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1SponsorsResponse&gt; ListSponsors(ListSponsorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists sponsors on one event owned by the key's organization, newest first. eventId is required; page with ?limit= (1-100, default 25) and ?cursor=. Objects match the Sponsor shape emitted by webhooks and POST /api/v1/sponsors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.ListSponsors(new ListSponsorsRequest { EventId = "some example string" });
    // TODO: Handle 'response' of type ApiV1SponsorsResponse
}
catch (ApiException<ListSponsorsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSponsorsRequest](src/AgendaforgeApp/Requests/Records/ListSponsorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1SponsorsResponse](src/AgendaforgeApp/Models/ApiV1SponsorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[ListSponsorsError](src/AgendaforgeApp/Errors/ListSponsorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksApi

> Source: [WebhooksApi](src/AgendaforgeApp/Api/WebhooksApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ApiV1TriggersSampleResponse&gt;&gt; GetTriggerSample(GetTriggerSampleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns recent records for field mapping in integration builders. Each object matches the payload field of a live webhook delivery exactly; the delivery additionally wraps it in an { event, timestamp, payload } envelope. May be an empty array for a new organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.GetTriggerSample(new GetTriggerSampleRequest
    {
        Event = WebhookEventEnum.ContactAdded,
    });
    // TODO: Handle 'response' of type IReadOnlyList<ApiV1TriggersSampleResponse>
}
catch (ApiException<GetTriggerSampleError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTriggerSampleRequest](src/AgendaforgeApp/Requests/WebhooksApi/GetTriggerSampleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ApiV1TriggersSampleResponse](src/AgendaforgeApp/Models/AnyOf/ApiV1TriggersSampleResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[GetTriggerSampleError](src/AgendaforgeApp/Errors/GetTriggerSampleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1HooksResponse&gt; SubscribeHook(SubscribeHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Re-subscribing the same URL and event is a no-op that returns the existing subscription id. Each delivery POSTs an envelope of the form { event, timestamp, payload }, where payload is the resource object; map payload.* rather than the top level. Deliveries are retried up to 3 times and carry an X-Webhook-Signature header (HMAC-SHA256 of the raw request body, keyed with the endpoint signing secret). This endpoint does not return that secret, so a subscription made here cannot be verified; use a long, unguessable target URL over HTTPS. Webhooks added in the AgendaForge app show their secret once, at creation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.SubscribeHook(new SubscribeHookRequest
    {
        Body = new ApiV1HooksRequest { Event = WebhookEventEnum.ContactAdded, TargetUrl = "https://example.com" },
    });
    // TODO: Handle 'response' of type ApiV1HooksResponse
}
catch (ApiException<SubscribeHookError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubscribeHookRequest](src/AgendaforgeApp/Requests/WebhooksApi/SubscribeHookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1HooksResponse](src/AgendaforgeApp/Models/ApiV1HooksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[SubscribeHookError](src/AgendaforgeApp/Errors/SubscribeHookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1HooksResponseUnsubscribeHook&gt; UnsubscribeHook(UnsubscribeHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Idempotent: deleting an unknown or already-deleted id returns success.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.UnsubscribeHook(new UnsubscribeHookRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ApiV1HooksResponseUnsubscribeHook
}
catch (ApiException<UnsubscribeHookError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnsubscribeHookRequest](src/AgendaforgeApp/Requests/WebhooksApi/UnsubscribeHookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1HooksResponseUnsubscribeHook](src/AgendaforgeApp/Models/ApiV1HooksResponseUnsubscribeHook.cs)</code>

**OnError**: <code>[ApiException](src/AgendaforgeApp/Core/Exceptions/ApiException.cs)&lt;[UnsubscribeHookError](src/AgendaforgeApp/Errors/UnsubscribeHookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

