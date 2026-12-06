using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Extensions;
using AgendaforgeApp.Core.Models;

namespace AgendaforgeApp.Models.AnyOf;

[JsonConverter(typeof(ApiV1JobsResponseConverter))]
public record ApiV1JobsResponse
{
    private readonly Optional<Job> _jobValue;

    private readonly Optional<TicketsImportJob> _ticketsImportJobValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1JobsResponse(Optional<Job> jobValue,
        Optional<TicketsImportJob> ticketsImportJobValue,
        Optional<UnknownArm> unknownValue)
    {
        _jobValue = jobValue;
        _ticketsImportJobValue = ticketsImportJobValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1JobsResponse Job(Job value) => new(Optional<Job>.Some(value), default, default);

    public static ApiV1JobsResponse TicketsImportJob(TicketsImportJob value) =>
        new(default, Optional<TicketsImportJob>.Some(value), default);

    internal static ApiV1JobsResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetJob([NotNullWhen(true)] out Job? value) => _jobValue.TryGetValue(out value);

    public bool TryGetTicketsImportJob([NotNullWhen(true)] out TicketsImportJob? value) =>
        _ticketsImportJobValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1JobsResponse(Job value) => Job(value);

    public static implicit operator ApiV1JobsResponse(TicketsImportJob value) => TicketsImportJob(value);

    public TResult Match<TResult>(Func<Job, TResult> onJob,
        Func<TicketsImportJob, TResult> onTicketsImportJob,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetJob(out var jobValue) => onJob(jobValue),
            _ when TryGetTicketsImportJob(out var ticketsImportJobValue) => onTicketsImportJob(ticketsImportJobValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1JobsResponse)} holds no value.")
        };

    public void Match(Action<Job> onJob, Action<TicketsImportJob> onTicketsImportJob, Action<JsonElement> otherwise)
    {
        if (TryGetJob(out var jobValue)) onJob(jobValue);
        else if (TryGetTicketsImportJob(out var ticketsImportJobValue)) onTicketsImportJob(ticketsImportJobValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1JobsResponse)} holds no value.");
    }

    public virtual bool Equals(ApiV1JobsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetJob(out var value) => other.TryGetJob(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetTicketsImportJob(out var value) => other.TryGetTicketsImportJob(out var otherValue)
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

        if (TryGetJob(out var jobValue))
        {
            hash.Add(0);
            hash.AddValue(jobValue);
        }
        else if (TryGetTicketsImportJob(out var ticketsImportJobValue))
        {
            hash.Add(1);
            hash.AddValue(ticketsImportJobValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ApiV1JobsResponseConverter : JsonConverter<ApiV1JobsResponse>
{
    public override ApiV1JobsResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Job>(root, options, out var jobValue))
        {
            return ApiV1JobsResponse.Job(jobValue);
        }
        if (JsonSerializer.TryDeserialize<TicketsImportJob>(root, options, out var ticketsImportJobValue))
        {
            return ApiV1JobsResponse.TicketsImportJob(ticketsImportJobValue);
        }
        return ApiV1JobsResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ApiV1JobsResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetJob(out var jobValue))
        {
            JsonSerializer.Serialize(writer, jobValue, options);
        }
        else if (value.TryGetTicketsImportJob(out var ticketsImportJobValue))
        {
            JsonSerializer.Serialize(writer, ticketsImportJobValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ApiV1JobsResponse)} contains no valid value to serialize.");
        }
    }
}
