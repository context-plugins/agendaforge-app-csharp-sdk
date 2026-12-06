using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models;

public record ErrorResultTicketsImportJob
{
    /// <summary>
    /// Zero-based position in the tickets array.
    /// </summary>
    [JsonPropertyName("index")]
    public required int Index { get; init; }

    /// <summary>
    /// The row's reference, or null when it is withheld.
    /// </summary>
    [JsonPropertyName("reference")]
    public required string? Reference { get; init; }

    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
