using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models;

/// <summary>
/// Every non-2xx response carries this JSON shape. The code is machine-readable; the message is a human-readable resolution hint.
/// </summary>
public record Error
{
    [JsonPropertyName("error")]
    public required ErrorWithCode ErrorValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
