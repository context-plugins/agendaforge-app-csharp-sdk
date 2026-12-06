using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Extensions;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models;

public record CreateSessionRequest
{
    /// <summary>
    /// The event the session belongs to; must be owned by the key's organization.
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A session status id from this event. A session must be accepted before it can be scheduled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusId")]
    public string? StatusId { get; init; }

    /// <summary>
    /// keynote | talk | panel | workshop | lightning | break | networking | social | placeholder | other. Defaults to "talk".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Minutes; falls back to the type's default duration when omitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration")]
    public double? Duration { get; init; }

    /// <summary>
    /// ISO-8601 UTC timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public string? StartTime { get; init; }

    /// <summary>
    /// ISO-8601 UTC timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public string? EndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAttendees")]
    public double? MaxAttendees { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPublic")]
    public bool? IsPublic { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateSessionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventId.ValueEquals(other.EventId)
            && Title.ValueEquals(other.Title)
            && StatusId.ValueEquals(other.StatusId)
            && Type.ValueEquals(other.Type)
            && Description.ValueEquals(other.Description)
            && Duration.ValueEquals(other.Duration)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && MaxAttendees.ValueEquals(other.MaxAttendees)
            && IsPublic.ValueEquals(other.IsPublic)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventId);
        hash.AddValue(Title);
        hash.AddValue(StatusId);
        hash.AddValue(Type);
        hash.AddValue(Description);
        hash.AddValue(Duration);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(MaxAttendees);
        hash.AddValue(IsPublic);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
