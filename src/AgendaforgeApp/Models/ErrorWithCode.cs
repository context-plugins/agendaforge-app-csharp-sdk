using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Models;
using AgendaforgeApp.Models.Enums;

namespace AgendaforgeApp.Models;

public record ErrorWithCode
{
    [JsonPropertyName("code")]
    public required Code Code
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
