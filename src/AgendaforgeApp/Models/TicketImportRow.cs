using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Extensions;
using AgendaforgeApp.Core.Models;
using AgendaforgeApp.Core.Validation;
using AgendaforgeApp.Core.Validation.Attributes;
using AgendaforgeApp.Models.AnyOf;

namespace AgendaforgeApp.Models;

/// <summary>
/// One ticket. Unknown fields are ignored. A new reference needs a name (name, or firstName and lastName) and a ticketType; a reference that already exists may carry only what changed. Row problems fail only that row.
/// </summary>
public record TicketImportRow
{
    /// <summary>
    /// Your system's ticket or order line id. It is how a later request updates or cancels the same ticket, so keep it stable.
    /// </summary>
    [JsonPropertyName("reference")]
    [MaxLength(128)]
    public required string Reference
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Full name; split into first and last name. Ignored when firstName or lastName is sent. 120 characters at most.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstName")]
    public string? FirstName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastName")]
    public string? LastName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [MaxLength(254)]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company")]
    [MaxLength(160)]
    public string? Company { get; init; }

    /// <summary>
    /// Job title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    [MaxLength(160)]
    public string? Title { get; init; }

    /// <summary>
    /// Ticket type name. An unknown name creates the type. At most 50 different values per request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ticketType")]
    [MaxLength(80)]
    public string? TicketType { get; init; }

    /// <summary>
    /// Case-insensitive. Valid: valid, active, paid, complete, completed, confirmed, attending, issued. Cancelled: cancelled, canceled, void, voided. Refunded: refunded, refund. Any other word fails the row with unknown_status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("table")]
    [MaxLength(40)]
    public string? Table { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seat")]
    [MaxLength(20)]
    public string? Seat { get; init; }

    /// <summary>
    /// Optional. The value inside the attendee's existing QR code, so it scans at the door. Must be unique within the event. Stored only as a hash.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanKey")]
    [StringLength(128, MinimumLength = 8)]
    public string? ScanKey { get; init; }

    /// <summary>
    /// Purchase date as a date string (e.g. 2026-11-04) or a millisecond timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("purchasedAt")]
    public PurchasedAt? PurchasedAt { get; init; }

    /// <summary>
    /// Registration answers to keep with the ticket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answers")]
    [MaxLength(12)]
    public IReadOnlyList<Answer>? Answers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TicketImportRow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Reference.ValueEquals(other.Reference)
            && Name.ValueEquals(other.Name)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Email.ValueEquals(other.Email)
            && Company.ValueEquals(other.Company)
            && Title.ValueEquals(other.Title)
            && TicketType.ValueEquals(other.TicketType)
            && Status.ValueEquals(other.Status)
            && Table.ValueEquals(other.Table)
            && Seat.ValueEquals(other.Seat)
            && ScanKey.ValueEquals(other.ScanKey)
            && PurchasedAt.ValueEquals(other.PurchasedAt)
            && Answers.ValueEquals(other.Answers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Reference);
        hash.AddValue(Name);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Email);
        hash.AddValue(Company);
        hash.AddValue(Title);
        hash.AddValue(TicketType);
        hash.AddValue(Status);
        hash.AddValue(Table);
        hash.AddValue(Seat);
        hash.AddValue(ScanKey);
        hash.AddValue(PurchasedAt);
        hash.AddValue(Answers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
