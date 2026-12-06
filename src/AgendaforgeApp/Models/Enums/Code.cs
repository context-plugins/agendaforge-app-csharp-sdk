using System;
using System.Text.Json.Serialization;
using AgendaforgeApp.Core.Enum;

namespace AgendaforgeApp.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code Unauthenticated = new("UNAUTHENTICATED");

    public static readonly Code Forbidden = new("FORBIDDEN");

    public static readonly Code ValidationError = new("VALIDATION_ERROR");

    public static readonly Code PaymentRequired = new("PAYMENT_REQUIRED");

    public static readonly Code NotFound = new("NOT_FOUND");

    public static readonly Code RateLimited = new("RATE_LIMITED");

    public static readonly Code Conflict = new("CONFLICT");

    public static readonly Code Internal = new("INTERNAL");

    public TResult Match<TResult>(Func<TResult> onUnauthenticated,
        Func<TResult> onForbidden,
        Func<TResult> onValidationError,
        Func<TResult> onPaymentRequired,
        Func<TResult> onNotFound,
        Func<TResult> onRateLimited,
        Func<TResult> onConflict,
        Func<TResult> onInternal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unauthenticated => onUnauthenticated(),
            _ when this == Forbidden => onForbidden(),
            _ when this == ValidationError => onValidationError(),
            _ when this == PaymentRequired => onPaymentRequired(),
            _ when this == NotFound => onNotFound(),
            _ when this == RateLimited => onRateLimited(),
            _ when this == Conflict => onConflict(),
            _ when this == Internal => onInternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnauthenticated,
        Action onForbidden,
        Action onValidationError,
        Action onPaymentRequired,
        Action onNotFound,
        Action onRateLimited,
        Action onConflict,
        Action onInternal,
        Action<string> otherwise)
    {
        if (this == Unauthenticated) onUnauthenticated();
        else if (this == Forbidden) onForbidden();
        else if (this == ValidationError) onValidationError();
        else if (this == PaymentRequired) onPaymentRequired();
        else if (this == NotFound) onNotFound();
        else if (this == RateLimited) onRateLimited();
        else if (this == Conflict) onConflict();
        else if (this == Internal) onInternal();
        else otherwise(Value);
    }
}
