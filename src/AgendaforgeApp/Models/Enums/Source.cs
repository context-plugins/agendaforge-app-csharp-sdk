using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Enum;

namespace AgendaforgeApp.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source Zapier = new("zapier");

    public static readonly Source Make = new("make");

    public static readonly Source N8N = new("n8n");

    public TResult Match<TResult>(Func<TResult> onZapier,
        Func<TResult> onMake,
        Func<TResult> onN8N,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Zapier => onZapier(),
            _ when this == Make => onMake(),
            _ when this == N8N => onN8N(),
            _ => otherwise(Value)
        };

    public void Match(Action onZapier, Action onMake, Action onN8N, Action<string> otherwise)
    {
        if (this == Zapier) onZapier();
        else if (this == Make) onMake();
        else if (this == N8N) onN8N();
        else otherwise(Value);
    }
}
