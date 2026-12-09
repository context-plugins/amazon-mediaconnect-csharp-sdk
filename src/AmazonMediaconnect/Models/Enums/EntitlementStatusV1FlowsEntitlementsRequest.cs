using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// An indication of whether you want to enable the entitlement to allow access, or disable it to stop streaming content to the subscriber’s flow temporarily. If you don’t specify the entitlementStatus field in your request, MediaConnect leaves the value unchanged.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntitlementStatusV1FlowsEntitlementsRequest>))]
public sealed class EntitlementStatusV1FlowsEntitlementsRequest : OpenStringEnum<EntitlementStatusV1FlowsEntitlementsRequest>
{
    private EntitlementStatusV1FlowsEntitlementsRequest(string value) : base(value)
    {
    }

    public static readonly EntitlementStatusV1FlowsEntitlementsRequest Enabled = new("ENABLED");

    public static readonly EntitlementStatusV1FlowsEntitlementsRequest Disabled = new("DISABLED");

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
