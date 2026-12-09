using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The state of the instance. ACTIVE or INACTIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BridgePlacementVariantSqvzeh>))]
public sealed class BridgePlacementVariantSqvzeh : OpenStringEnum<BridgePlacementVariantSqvzeh>
{
    private BridgePlacementVariantSqvzeh(string value) : base(value)
    {
    }

    public static readonly BridgePlacementVariantSqvzeh Available = new("AVAILABLE");

    public static readonly BridgePlacementVariantSqvzeh Locked = new("LOCKED");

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
