using AgendaforgeApp.Models.Enums;

namespace AgendaforgeApp.Requests.WebhooksApi;

/// <summary>
/// The inputs of the GetTriggerSample operation.
/// </summary>
public sealed record GetTriggerSampleRequest
{
    public required WebhookEventEnum Event { get; init; }
}
