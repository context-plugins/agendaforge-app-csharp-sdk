using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Models;
using AgendaforgeApp.Core.Validation;
using AgendaforgeApp.Core.Validation.Attributes;
using AgendaforgeApp.Models.Enums;

namespace AgendaforgeApp.Models;

public record ApiV1HooksRequest
{
    /// <summary>
    /// Trigger event names accepted by POST /api/v1/hooks and GET /api/v1/triggers/{event}/sample.
    /// </summary>
    [JsonPropertyName("event")]
    public required WebhookEventEnum Event
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The http(s) URL deliveries are POSTed to.
    /// </summary>
    [JsonPropertyName("targetUrl")]
    [Format(FormatKind.Uri)]
    public required string TargetUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
