using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Extensions;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models;

/// <summary>
/// Emitted identically by webhook deliveries, trigger samples, and the create response.
/// </summary>
public record Sponsor
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventId")]
    public string? EventId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orgId")]
    public string? OrgId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tierId")]
    public string? TierId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tierName")]
    public string? TierName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("website")]
    public string? Website { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logoUrl")]
    public string? LogoUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logoLightUrl")]
    public string? LogoLightUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasBooth")]
    public bool? HasBooth { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignedPortal")]
    public string? AssignedPortal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryContactId")]
    public string? PrimaryContactId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryContact")]
    public ContactSummary? PrimaryContact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyDictionary<string, JsonElement>? CustomFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submissionId")]
    public string? SubmissionId { get; init; }

    /// <summary>
    /// ISO-8601 UTC timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Sponsor? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && EventId.ValueEquals(other.EventId)
            && OrgId.ValueEquals(other.OrgId)
            && Name.ValueEquals(other.Name)
            && TierId.ValueEquals(other.TierId)
            && TierName.ValueEquals(other.TierName)
            && Website.ValueEquals(other.Website)
            && Description.ValueEquals(other.Description)
            && LogoUrl.ValueEquals(other.LogoUrl)
            && LogoLightUrl.ValueEquals(other.LogoLightUrl)
            && HasBooth.ValueEquals(other.HasBooth)
            && AssignedPortal.ValueEquals(other.AssignedPortal)
            && PrimaryContactId.ValueEquals(other.PrimaryContactId)
            && PrimaryContact.ValueEquals(other.PrimaryContact)
            && CustomFields.ValueEquals(other.CustomFields)
            && SubmissionId.ValueEquals(other.SubmissionId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(EventId);
        hash.AddValue(OrgId);
        hash.AddValue(Name);
        hash.AddValue(TierId);
        hash.AddValue(TierName);
        hash.AddValue(Website);
        hash.AddValue(Description);
        hash.AddValue(LogoUrl);
        hash.AddValue(LogoLightUrl);
        hash.AddValue(HasBooth);
        hash.AddValue(AssignedPortal);
        hash.AddValue(PrimaryContactId);
        hash.AddValue(PrimaryContact);
        hash.AddValue(CustomFields);
        hash.AddValue(SubmissionId);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
