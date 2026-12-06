using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Extensions;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models;

public record ApiV1SponsorsResponse
{
    [JsonPropertyName("data")]
    public required IReadOnlyList<Sponsor> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True when another page exists after this one.
    /// </summary>
    [JsonPropertyName("hasMore")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Opaque cursor for the next page; pass it back as ?cursor=. Null on the last page.
    /// </summary>
    [JsonPropertyName("nextCursor")]
    public required string? NextCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1SponsorsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Data.ValueEquals(other.Data)
            && HasMore.ValueEquals(other.HasMore)
            && NextCursor.ValueEquals(other.NextCursor)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Data);
        hash.AddValue(HasMore);
        hash.AddValue(NextCursor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
