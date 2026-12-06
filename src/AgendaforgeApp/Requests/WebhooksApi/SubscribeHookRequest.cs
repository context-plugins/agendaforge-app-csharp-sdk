using AgendaforgeApp.Models;
using AgendaforgeApp.Models.Enums;

namespace AgendaforgeApp.Requests.WebhooksApi;

/// <summary>
/// The inputs of the SubscribeHook operation.
/// </summary>
public sealed record SubscribeHookRequest
{
    /// <summary>
    /// Tags the platform the subscription belongs to. Anything other than "make" or "n8n" (including omitting the parameter) records "zapier".
    /// </summary>
    public Source? Source { get; init; }

    public required ApiV1HooksRequest Body { get; init; }
}
