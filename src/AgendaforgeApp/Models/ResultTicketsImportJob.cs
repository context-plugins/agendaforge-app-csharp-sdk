using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Extensions;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models;

public record ResultTicketsImportJob
{
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    /// <summary>
    /// Rows handled so far, failed rows included; equals total when done.
    /// </summary>
    [JsonPropertyName("processed")]
    public required int Processed { get; init; }

    /// <summary>
    /// New tickets.
    /// </summary>
    [JsonPropertyName("created")]
    public required int Created { get; init; }

    /// <summary>
    /// Existing tickets that changed.
    /// </summary>
    [JsonPropertyName("updated")]
    public required int Updated { get; init; }

    /// <summary>
    /// Existing tickets with nothing to change.
    /// </summary>
    [JsonPropertyName("unchanged")]
    public required int Unchanged { get; init; }

    /// <summary>
    /// Tickets cancelled or refunded.
    /// </summary>
    [JsonPropertyName("cancelled")]
    public required int Cancelled { get; init; }

    /// <summary>
    /// Cancelled or refunded tickets made valid again.
    /// </summary>
    [JsonPropertyName("restored")]
    public required int Restored { get; init; }

    /// <summary>
    /// Rows not applied.
    /// </summary>
    [JsonPropertyName("failed")]
    public required int Failed { get; init; }

    /// <summary>
    /// Row failures (first 50). code is one of missing_reference, reference_too_long, reference_mangled, reference_reserved, duplicate_reference, missing_name, invalid_email, missing_ticket_type, unknown_status, scan_key_reserved, scan_key_length, scan_key_taken, invalid_date, field_too_long, missing_fields, checked_in, event_full, type_catalogue_full. A job that stops early reports one CONFLICT entry and status failed.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<ErrorResultTicketsImportJob> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResultTicketsImportJob? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Total.ValueEquals(other.Total)
            && Processed.ValueEquals(other.Processed)
            && Created.ValueEquals(other.Created)
            && Updated.ValueEquals(other.Updated)
            && Unchanged.ValueEquals(other.Unchanged)
            && Cancelled.ValueEquals(other.Cancelled)
            && Restored.ValueEquals(other.Restored)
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
        hash.AddValue(Updated);
        hash.AddValue(Unchanged);
        hash.AddValue(Cancelled);
        hash.AddValue(Restored);
        hash.AddValue(Failed);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
