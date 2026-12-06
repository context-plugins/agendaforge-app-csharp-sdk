using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models;

public record ErrorResult
{
    [JsonPropertyName("index")]
    public required int Index { get; init; }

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
