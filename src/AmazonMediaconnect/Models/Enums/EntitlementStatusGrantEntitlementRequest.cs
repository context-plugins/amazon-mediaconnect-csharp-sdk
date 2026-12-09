using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// An indication of whether the new entitlement should be enabled or disabled as soon as it is created. If you don’t specify the entitlementStatus field in your request, MediaConnect sets it to ENABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntitlementStatusGrantEntitlementRequest>))]
public sealed class EntitlementStatusGrantEntitlementRequest : OpenStringEnum<EntitlementStatusGrantEntitlementRequest>
{
    private EntitlementStatusGrantEntitlementRequest(string value) : base(value)
    {
    }

    public static readonly EntitlementStatusGrantEntitlementRequest Enabled = new("ENABLED");

    public static readonly EntitlementStatusGrantEntitlementRequest Disabled = new("DISABLED");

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
