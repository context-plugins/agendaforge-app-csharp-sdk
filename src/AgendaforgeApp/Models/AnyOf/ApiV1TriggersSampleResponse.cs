using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Extensions;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models.AnyOf;

[JsonConverter(typeof(ApiV1TriggersSampleResponseConverter))]
public record ApiV1TriggersSampleResponse
{
    private readonly Optional<Contact> _contactValue;

    private readonly Optional<Session> _sessionValue;

    private readonly Optional<Sponsor> _sponsorValue;

    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1TriggersSampleResponse(Optional<Contact> contactValue,
        Optional<Session> sessionValue,
        Optional<Sponsor> sponsorValue,
        Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _contactValue = contactValue;
        _sessionValue = sessionValue;
        _sponsorValue = sponsorValue;
        _mapOfJsonElementValue = mapOfJsonElementValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1TriggersSampleResponse Contact(Contact value) =>
        new(Optional<Contact>.Some(value), default, default, default, default);

    public static ApiV1TriggersSampleResponse Session(Session value) =>
        new(default, Optional<Session>.Some(value), default, default, default);

    public static ApiV1TriggersSampleResponse Sponsor(Sponsor value) =>
        new(default, default, Optional<Sponsor>.Some(value), default, default);

    public static ApiV1TriggersSampleResponse MapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(
            default,
            default,
            default,
            Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value.ToOrdinalDictionary()),
            default);

    internal static ApiV1TriggersSampleResponse Unknown(JsonElement value) =>
        new(default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetContact([NotNullWhen(true)] out Contact? value) => _contactValue.TryGetValue(out value);

    public bool TryGetSession([NotNullWhen(true)] out Session? value) => _sessionValue.TryGetValue(out value);

    public bool TryGetSponsor([NotNullWhen(true)] out Sponsor? value) => _sponsorValue.TryGetValue(out value);

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1TriggersSampleResponse(Contact value) => Contact(value);

    public static implicit operator ApiV1TriggersSampleResponse(Session value) => Session(value);

    public static implicit operator ApiV1TriggersSampleResponse(Sponsor value) => Sponsor(value);

    public TResult Match<TResult>(Func<Contact, TResult> onContact,
        Func<Session, TResult> onSession,
        Func<Sponsor, TResult> onSponsor,
        Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContact(out var contactValue) => onContact(contactValue),
            _ when TryGetSession(out var sessionValue) => onSession(sessionValue),
            _ when TryGetSponsor(out var sponsorValue) => onSponsor(sponsorValue),
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1TriggersSampleResponse)} holds no value.")
        };

    public void Match(Action<Contact> onContact,
        Action<Session> onSession,
        Action<Sponsor> onSponsor,
        Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetContact(out var contactValue)) onContact(contactValue);
        else if (TryGetSession(out var sessionValue)) onSession(sessionValue);
        else if (TryGetSponsor(out var sponsorValue)) onSponsor(sponsorValue);
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1TriggersSampleResponse)} holds no value.");
    }

    public virtual bool Equals(ApiV1TriggersSampleResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetContact(out var value) => other.TryGetContact(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetSession(out var value) => other.TryGetSession(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetSponsor(out var value) => other.TryGetSponsor(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfJsonElement(out var value) => other.TryGetMapOfJsonElement(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetContact(out var contactValue))
        {
            hash.Add(0);
            hash.AddValue(contactValue);
        }
        else if (TryGetSession(out var sessionValue))
        {
            hash.Add(1);
            hash.AddValue(sessionValue);
        }
        else if (TryGetSponsor(out var sponsorValue))
        {
            hash.Add(2);
            hash.AddValue(sponsorValue);
        }
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue))
        {
            hash.Add(3);
            hash.AddValue(mapOfJsonElementValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(4);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ApiV1TriggersSampleResponseConverter : JsonConverter<ApiV1TriggersSampleResponse>
{
    public override ApiV1TriggersSampleResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Contact>(root, options, out var contactValue))
        {
            return ApiV1TriggersSampleResponse.Contact(contactValue);
        }
        if (JsonSerializer.TryDeserialize<Session>(root, options, out var sessionValue))
        {
            return ApiV1TriggersSampleResponse.Session(sessionValue);
        }
        if (JsonSerializer.TryDeserialize<Sponsor>(root, options, out var sponsorValue))
        {
            return ApiV1TriggersSampleResponse.Sponsor(sponsorValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, JsonElement>>(
            root,
            options,
            out var mapOfJsonElementValue))
        {
            return ApiV1TriggersSampleResponse.MapOfJsonElement(mapOfJsonElementValue);
        }
        return ApiV1TriggersSampleResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ApiV1TriggersSampleResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetContact(out var contactValue))
        {
            JsonSerializer.Serialize(writer, contactValue, options);
        }
        else if (value.TryGetSession(out var sessionValue))
        {
            JsonSerializer.Serialize(writer, sessionValue, options);
        }
        else if (value.TryGetSponsor(out var sponsorValue))
        {
            JsonSerializer.Serialize(writer, sponsorValue, options);
        }
        else if (value.TryGetMapOfJsonElement(out var mapOfJsonElementValue))
        {
            JsonSerializer.Serialize(writer, mapOfJsonElementValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ApiV1TriggersSampleResponse)} contains no valid value to serialize.");
        }
    }
}
