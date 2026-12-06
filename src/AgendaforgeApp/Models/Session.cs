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
public record Session
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventId")]
    public string? EventId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventName")]
    public string? EventName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventNumber")]
    public double? EventNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orgId")]
    public string? OrgId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trackId")]
    public string? TrackId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trackName")]
    public string? TrackName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roomId")]
    public string? RoomId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roomName")]
    public string? RoomName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public string? StartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public string? EndTime { get; init; }

    /// <summary>
    /// Minutes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration")]
    public double? Duration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAttendees")]
    public double? MaxAttendees { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPublic")]
    public bool? IsPublic { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isTentative")]
    public bool? IsTentative { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentSessionId")]
    public string? ParentSessionId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyDictionary<string, JsonElement>? CustomFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    /// <summary>
    /// ISO-8601 UTC timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("speakers")]
    public IReadOnlyList<SessionSpeakerRef>? Speakers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Session? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && EventId.ValueEquals(other.EventId)
            && EventName.ValueEquals(other.EventName)
            && EventNumber.ValueEquals(other.EventNumber)
            && OrgId.ValueEquals(other.OrgId)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && Type.ValueEquals(other.Type)
            && Status.ValueEquals(other.Status)
            && TrackId.ValueEquals(other.TrackId)
            && TrackName.ValueEquals(other.TrackName)
            && RoomId.ValueEquals(other.RoomId)
            && RoomName.ValueEquals(other.RoomName)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && Duration.ValueEquals(other.Duration)
            && MaxAttendees.ValueEquals(other.MaxAttendees)
            && Tags.ValueEquals(other.Tags)
            && IsPublic.ValueEquals(other.IsPublic)
            && IsTentative.ValueEquals(other.IsTentative)
            && ParentSessionId.ValueEquals(other.ParentSessionId)
            && CustomFields.ValueEquals(other.CustomFields)
            && Source.ValueEquals(other.Source)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Speakers.ValueEquals(other.Speakers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(EventId);
        hash.AddValue(EventName);
        hash.AddValue(EventNumber);
        hash.AddValue(OrgId);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(Type);
        hash.AddValue(Status);
        hash.AddValue(TrackId);
        hash.AddValue(TrackName);
        hash.AddValue(RoomId);
        hash.AddValue(RoomName);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(Duration);
        hash.AddValue(MaxAttendees);
        hash.AddValue(Tags);
        hash.AddValue(IsPublic);
        hash.AddValue(IsTentative);
        hash.AddValue(ParentSessionId);
        hash.AddValue(CustomFields);
        hash.AddValue(Source);
        hash.AddValue(CreatedAt);
        hash.AddValue(Speakers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
