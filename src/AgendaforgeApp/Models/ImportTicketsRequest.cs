using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Extensions;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models;

public record ImportTicketsRequest
{
    /// <summary>
    /// The event to import into; must be owned by the key's organization, activated, and set up for imported tickets.
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("tickets")]
    [MinLength(1)]
    [MaxLength(1000)]
    public required IReadOnlyList<TicketImportRow> Tickets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A ticket that has already been checked in is cancelled or refunded only when this is true. Otherwise that row fails with the checked_in code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confirmCheckedInCancels")]
    public bool? ConfirmCheckedInCancels { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImportTicketsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventId.ValueEquals(other.EventId)
            && Tickets.ValueEquals(other.Tickets)
            && ConfirmCheckedInCancels.ValueEquals(other.ConfirmCheckedInCancels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventId);
        hash.AddValue(Tickets);
        hash.AddValue(ConfirmCheckedInCancels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
