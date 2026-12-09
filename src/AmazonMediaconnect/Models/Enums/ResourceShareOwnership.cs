using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates whether this account owns the destination endpoint or consumes it from another account through RAM.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceShareOwnership>))]
public sealed class ResourceShareOwnership : OpenStringEnum<ResourceShareOwnership>
{
    private ResourceShareOwnership(string value) : base(value)
    {
    }

    public static readonly ResourceShareOwnership Owned = new("OWNED");

    public static readonly ResourceShareOwnership Consumed = new("CONSUMED");

    public TResult Match<TResult>(Func<TResult> onOwned, Func<TResult> onConsumed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Owned => onOwned(),
            _ when this == Consumed => onConsumed(),
            _ => otherwise(Value)
        };

    public void Match(Action onOwned, Action onConsumed, Action<string> otherwise)
    {
        if (this == Owned) onOwned();
        else if (this == Consumed) onConsumed();
        else otherwise(Value);
    }
}
