using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of failover you choose for this flow. MERGE combines the source streams into a single stream, allowing graceful recovery from any single-source loss. FAILOVER allows switching between different streams.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailoverMode>))]
public sealed class FailoverMode : OpenStringEnum<FailoverMode>
{
    private FailoverMode(string value) : base(value)
    {
    }

    public static readonly FailoverMode Merge = new("MERGE");

    public static readonly FailoverMode Failover = new("FAILOVER");

    public TResult Match<TResult>(Func<TResult> onMerge, Func<TResult> onFailover, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Merge => onMerge(),
            _ when this == Failover => onFailover(),
            _ => otherwise(Value)
        };

    public void Match(Action onMerge, Action onFailover, Action<string> otherwise)
    {
        if (this == Merge) onMerge();
        else if (this == Failover) onFailover();
        else otherwise(Value);
    }
}
