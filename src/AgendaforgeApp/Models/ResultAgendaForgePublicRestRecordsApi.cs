using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Models;
using AgendaforgeApp.Models.Enums;

namespace AgendaforgeApp.Models;

public record ResultAgendaForgePublicRestRecordsApi
{
    /// <summary>
    /// Position in the request array.
    /// </summary>
    [JsonPropertyName("index")]
    public required int Index { get; init; }

    [JsonPropertyName("status")]
    public required StatusAgendaForgePublicRestRecordsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Emitted identically by webhook deliveries, trigger samples, and the create response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public Contact? Contact { get; init; }

    /// <summary>
    /// Present when status is "error"; same code vocabulary as top-level errors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public ErrorResultAgendaForgePublicRestRecordsApi? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
