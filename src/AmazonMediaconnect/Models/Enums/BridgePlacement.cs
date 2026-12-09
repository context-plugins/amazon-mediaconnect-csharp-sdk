using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The availability of the instance to host new bridges. The bridgePlacement property can be LOCKED or AVAILABLE. If it is LOCKED, no new bridges can be deployed to this instance. If it is AVAILABLE, new bridges can be deployed to this instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BridgePlacement>))]
public sealed class BridgePlacement : OpenStringEnum<BridgePlacement>
{
    private BridgePlacement(string value) : base(value)
    {
    }

    public static readonly BridgePlacement Available = new("AVAILABLE");

    public static readonly BridgePlacement Locked = new("LOCKED");

    public TResult Match<TResult>(Func<TResult> onAvailable, Func<TResult> onLocked, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Locked => onLocked(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onLocked, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Locked) onLocked();
        else otherwise(Value);
    }
}
