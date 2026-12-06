<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksApi — operations

Accessor: `client.WebhooksApi` · Source: `src/AgendaforgeApp/Api/WebhooksApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetTriggerSample

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `GetTriggerSample(GetTriggerSampleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Event`
- **Returns**: `IReadOnlyList<ApiV1TriggersSampleResponse>`
- **Error**: `ApiException<GetTriggerSampleError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTriggerSampleRequest` | `src/AgendaforgeApp/Requests/WebhooksApi/GetTriggerSampleRequest.cs` |
| `WebhookEventEnum` | `src/AgendaforgeApp/Models/Enums/WebhookEventEnum.cs` |
| `ApiV1TriggersSampleResponse` | `src/AgendaforgeApp/Models/AnyOf/ApiV1TriggersSampleResponse.cs` |
| `GetTriggerSampleError` | `src/AgendaforgeApp/Errors/GetTriggerSampleError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

### SubscribeHook

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `SubscribeHook(SubscribeHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `source` ← `Source`
- **Returns**: `ApiV1HooksResponse`
- **Error**: `ApiException<SubscribeHookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubscribeHookRequest` | `src/AgendaforgeApp/Requests/WebhooksApi/SubscribeHookRequest.cs` |
| `Source` | `src/AgendaforgeApp/Models/Enums/Source.cs` |
| `ApiV1HooksRequest` | `src/AgendaforgeApp/Models/ApiV1HooksRequest.cs` |
| `ApiV1HooksResponse` | `src/AgendaforgeApp/Models/ApiV1HooksResponse.cs` |
| `SubscribeHookError` | `src/AgendaforgeApp/Errors/SubscribeHookError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

### UnsubscribeHook

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `UnsubscribeHook(UnsubscribeHookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1HooksResponseUnsubscribeHook`
- **Error**: `ApiException<UnsubscribeHookError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnsubscribeHookRequest` | `src/AgendaforgeApp/Requests/WebhooksApi/UnsubscribeHookRequest.cs` |
| `ApiV1HooksResponseUnsubscribeHook` | `src/AgendaforgeApp/Models/ApiV1HooksResponseUnsubscribeHook.cs` |
| `UnsubscribeHookError` | `src/AgendaforgeApp/Errors/UnsubscribeHookError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

