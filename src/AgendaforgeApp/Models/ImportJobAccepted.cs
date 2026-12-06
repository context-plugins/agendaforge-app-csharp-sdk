using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Models;
using AgendaforgeApp.Core.Validation;
using AgendaforgeApp.Core.Validation.Attributes;

namespace AgendaforgeApp.Models;

public record ImportJobAccepted
{
    /// <summary>
    /// Opaque job id.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("type")]
    public string Type { get; } = "contacts_import";

    [JsonPropertyName("status")]
    public string Status { get; } = "pending";

    /// <summary>
    /// Items accepted for processing.
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    /// <summary>
    /// Poll this URL (GET, same authentication) for progress.
    /// </summary>
    [JsonPropertyName("statusUrl")]
    [Format(FormatKind.Uri)]
    public required string StatusUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
