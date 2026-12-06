using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Enum;

namespace AgendaforgeApp.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAgendaForgePublicRestRecordsApi>))]
public sealed class StatusAgendaForgePublicRestRecordsApi : OpenStringEnum<StatusAgendaForgePublicRestRecordsApi>
{
    private StatusAgendaForgePublicRestRecordsApi(string value) : base(value)
    {
    }

    public static readonly StatusAgendaForgePublicRestRecordsApi Created = new("created");

    public static readonly StatusAgendaForgePublicRestRecordsApi Error = new("error");

    public TResult Match<TResult>(Func<TResult> onCreated, Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onError, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
