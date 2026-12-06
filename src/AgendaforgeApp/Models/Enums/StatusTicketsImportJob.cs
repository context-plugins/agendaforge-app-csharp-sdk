using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Enum;

namespace AgendaforgeApp.Models.Enums;

/// <summary>
/// completed in a 200 response; pending in a 202 response. Terminal states are completed and failed; keep polling until one is reached.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTicketsImportJob>))]
public sealed class StatusTicketsImportJob : OpenStringEnum<StatusTicketsImportJob>
{
    private StatusTicketsImportJob(string value) : base(value)
    {
    }

    public static readonly StatusTicketsImportJob Pending = new("pending");

    public static readonly StatusTicketsImportJob Processing = new("processing");

    public static readonly StatusTicketsImportJob Completed = new("completed");

    public static readonly StatusTicketsImportJob Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onProcessing,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Processing => onProcessing(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onProcessing,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Processing) onProcessing();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
