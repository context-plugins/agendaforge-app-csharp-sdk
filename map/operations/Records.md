<!-- Generated file — do not edit; regenerated with the SDK. -->

# Records — operations

Accessor: `client.Records` · Source: `src/AgendaforgeApp/Api/Records.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateContact

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `CreateContact(CreateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Contact`
- **Error**: `ApiException<CreateContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactOperationRequest` | `src/AgendaforgeApp/Requests/Records/CreateContactOperationRequest.cs` |
| `CreateContactRequest` | `src/AgendaforgeApp/Models/CreateContactRequest.cs` |
| `Contact` | `src/AgendaforgeApp/Models/Contact.cs` |
| `CreateContactError` | `src/AgendaforgeApp/Errors/CreateContactError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

### CreateContactsBatch

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `CreateContactsBatch(CreateContactsBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `BatchContactsResponse`
- **Error**: `ApiException<CreateContactsBatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactsBatchRequest` | `src/AgendaforgeApp/Requests/Records/CreateContactsBatchRequest.cs` |
| `BatchContactsRequest` | `src/AgendaforgeApp/Models/BatchContactsRequest.cs` |
| `BatchContactsResponse` | `src/AgendaforgeApp/Models/BatchContactsResponse.cs` |
| `CreateContactsBatchError` | `src/AgendaforgeApp/Errors/CreateContactsBatchError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

### CreateSession

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `CreateSession(CreateSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Session`
- **Error**: `ApiException<CreateSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSessionOperationRequest` | `src/AgendaforgeApp/Requests/Records/CreateSessionOperationRequest.cs` |
| `CreateSessionRequest` | `src/AgendaforgeApp/Models/CreateSessionRequest.cs` |
| `Session` | `src/AgendaforgeApp/Models/Session.cs` |
| `CreateSessionError` | `src/AgendaforgeApp/Errors/CreateSessionError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

### CreateSponsor

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `CreateSponsor(CreateSponsorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Sponsor`
- **Error**: `ApiException<CreateSponsorError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSponsorOperationRequest` | `src/AgendaforgeApp/Requests/Records/CreateSponsorOperationRequest.cs` |
| `CreateSponsorRequest` | `src/AgendaforgeApp/Models/CreateSponsorRequest.cs` |
| `Sponsor` | `src/AgendaforgeApp/Models/Sponsor.cs` |
| `CreateSponsorError` | `src/AgendaforgeApp/Errors/CreateSponsorError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

### ListContacts

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `ListContacts(ListContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiV1ContactsResponse`
- **Error**: `ApiException<ListContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactsRequest` | `src/AgendaforgeApp/Requests/Records/ListContactsRequest.cs` |
| `ApiV1ContactsResponse` | `src/AgendaforgeApp/Models/ApiV1ContactsResponse.cs` |
| `ListContactsError` | `src/AgendaforgeApp/Errors/ListContactsError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

### ListSessions

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `ListSessions(ListSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `eventId` ← `EventId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiV1SessionsResponse`
- **Error**: `ApiException<ListSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSessionsRequest` | `src/AgendaforgeApp/Requests/Records/ListSessionsRequest.cs` |
| `ApiV1SessionsResponse` | `src/AgendaforgeApp/Models/ApiV1SessionsResponse.cs` |
| `ListSessionsError` | `src/AgendaforgeApp/Errors/ListSessionsError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

### ListSponsors

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `ListSponsors(ListSponsorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Query params (wire ← C#)**: `eventId` ← `EventId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiV1SponsorsResponse`
- **Error**: `ApiException<ListSponsorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSponsorsRequest` | `src/AgendaforgeApp/Requests/Records/ListSponsorsRequest.cs` |
| `ApiV1SponsorsResponse` | `src/AgendaforgeApp/Models/ApiV1SponsorsResponse.cs` |
| `ListSponsorsError` | `src/AgendaforgeApp/Errors/ListSponsorsError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

