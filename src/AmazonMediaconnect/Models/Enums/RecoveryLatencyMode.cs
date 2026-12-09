using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The recovery latency mode for the router fabric connection. Valid values include the following: BALANCED (default) – Optimizes for stream quality. LOW_LATENCY – Reduces latency at the potential cost of stream quality under adverse network conditions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecoveryLatencyMode>))]
public sealed class RecoveryLatencyMode : OpenStringEnum<RecoveryLatencyMode>
{
    private RecoveryLatencyMode(string value) : base(value)
    {
    }

    public static readonly RecoveryLatencyMode Balanced = new("BALANCED");

    public static readonly RecoveryLatencyMode LowLatency = new("LOW_LATENCY");

    public TResult Match<TResult>(Func<TResult> onBalanced,
        Func<TResult> onLowLatency,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Balanced => onBalanced(),
            _ when this == LowLatency => onLowLatency(),
            _ => otherwise(Value)
        };

    public void Match(Action onBalanced, Action onLowLatency, Action<string> otherwise)
    {
        if (this == Balanced) onBalanced();
        else if (this == LowLatency) onLowLatency();
        else otherwise(Value);
    }
}
