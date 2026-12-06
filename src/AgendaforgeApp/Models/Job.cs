using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Models;
using AgendaforgeApp.Models.Enums;

namespace AgendaforgeApp.Models;

public record Job
{
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("type")]
    public string Type { get; } = "contacts_import";

    /// <summary>
    /// Terminal states are completed and failed; keep polling until one is reached.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO-8601 UTC timestamp.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO-8601 UTC timestamp; null until the job reaches a terminal state.
    /// </summary>
    [JsonPropertyName("completedAt")]
    public required string? CompletedAt { get; init; }

    [JsonPropertyName("result")]
    public required Result Result
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
