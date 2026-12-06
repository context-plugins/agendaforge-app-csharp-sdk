<!-- Generated file — do not edit; regenerated with the SDK. -->

# Jobs — operations

Accessor: `client.Jobs` · Source: `src/AgendaforgeApp/Api/Jobs.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetJob

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey` OR `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `GetJob(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1JobsResponse`
- **Error**: `ApiException<GetJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetJobRequest` | `src/AgendaforgeApp/Requests/Jobs/GetJobRequest.cs` |
| `ApiV1JobsResponse` | `src/AgendaforgeApp/Models/AnyOf/ApiV1JobsResponse.cs` |
| `GetJobError` | `src/AgendaforgeApp/Errors/GetJobError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

### ImportContacts

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `ImportContacts(ImportContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ImportJobAccepted`
- **Error**: `ApiException<ImportContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportContactsOperationRequest` | `src/AgendaforgeApp/Requests/Jobs/ImportContactsOperationRequest.cs` |
| `ImportContactsRequest` | `src/AgendaforgeApp/Models/ImportContactsRequest.cs` |
| `ImportJobAccepted` | `src/AgendaforgeApp/Models/ImportJobAccepted.cs` |
| `ImportContactsError` | `src/AgendaforgeApp/Errors/ImportContactsError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

### ImportTickets

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `ImportTickets(ImportTicketsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `TicketsImportJob`
- **Error**: `ApiException<ImportTicketsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportTicketsOperationRequest` | `src/AgendaforgeApp/Requests/Jobs/ImportTicketsOperationRequest.cs` |
| `ImportTicketsRequest` | `src/AgendaforgeApp/Models/ImportTicketsRequest.cs` |
| `TicketsImportJob` | `src/AgendaforgeApp/Models/TicketsImportJob.cs` |
| `ImportTicketsError` | `src/AgendaforgeApp/Errors/ImportTicketsError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

