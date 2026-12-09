using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The status of your reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReservationState>))]
public sealed class ReservationState : OpenStringEnum<ReservationState>
{
    private ReservationState(string value) : base(value)
    {
    }

    public static readonly ReservationState Active = new("ACTIVE");

    public static readonly ReservationState Expired = new("EXPIRED");

    public static readonly ReservationState Processing = new("PROCESSING");

    public static readonly ReservationState Canceled = new("CANCELED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onExpired,
        Func<TResult> onProcessing,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ when this == Processing => onProcessing(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onExpired,
        Action onProcessing,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else if (this == Processing) onProcessing();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
