using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Extensions;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models;

public record Result
{
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    /// <summary>
    /// Items handled so far; equals total when done.
    /// </summary>
    [JsonPropertyName("processed")]
    public required int Processed { get; init; }

    [JsonPropertyName("created")]
    public required int Created { get; init; }

    [JsonPropertyName("failed")]
    public required int Failed { get; init; }

    /// <summary>
    /// Per-item failures (first 50), each with the failing input index.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<ErrorResult> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Result? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Total.ValueEquals(other.Total)
            && Processed.ValueEquals(other.Processed)
            && Created.ValueEquals(other.Created)
            && Failed.ValueEquals(other.Failed)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Total);
        hash.AddValue(Processed);
        hash.AddValue(Created);
        hash.AddValue(Failed);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
