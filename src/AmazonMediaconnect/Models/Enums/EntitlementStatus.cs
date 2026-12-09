using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// An indication of whether the entitlement is enabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntitlementStatus>))]
public sealed class EntitlementStatus : OpenStringEnum<EntitlementStatus>
{
    private EntitlementStatus(string value) : base(value)
    {
    }

    public static readonly EntitlementStatus Enabled = new("ENABLED");

    public static readonly EntitlementStatus Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
