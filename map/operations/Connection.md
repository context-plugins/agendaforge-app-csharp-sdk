<!-- Generated file — do not edit; regenerated with the SDK. -->

# Connection — operations

Accessor: `client.Connection` · Source: `src/AgendaforgeApp/Api/Connection.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetMe

- **Auth**: `options.BearerApiKey` OR `options.HeaderApiKey`
- **Signature**: `GetMe(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1MeResponse`
- **Error**: `ApiException<GetMeError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiV1MeResponse` | `src/AgendaforgeApp/Models/ApiV1MeResponse.cs` |
| `GetMeError` | `src/AgendaforgeApp/Errors/GetMeError.cs` |
| `Error` | `src/AgendaforgeApp/Models/Error.cs` |

