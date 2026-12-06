namespace AgendaforgeApp.Requests.WebhooksApi;

/// <summary>
/// The inputs of the UnsubscribeHook operation.
/// </summary>
public sealed record UnsubscribeHookRequest
{
    /// <summary>
    /// The subscription id returned by POST /api/v1/hooks.
    /// </summary>
    public required string Id { get; init; }
}
