using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Extensions;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models;

public record BatchContactsResponse
{
    /// <summary>
    /// One entry per input item, in input order.
    /// </summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<ResultAgendaForgePublicRestRecordsApi> Results
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("summary")]
    public required Summary Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchContactsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Results.ValueEquals(other.Results)
            && Summary.ValueEquals(other.Summary)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Results);
        hash.AddValue(Summary);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
