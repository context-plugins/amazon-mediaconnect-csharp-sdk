using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates whether to enable or disable router integration for this flow source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RouterIntegrationStateV1FlowsSourceRequest>))]
public sealed class RouterIntegrationStateV1FlowsSourceRequest : OpenStringEnum<RouterIntegrationStateV1FlowsSourceRequest>
{
    private RouterIntegrationStateV1FlowsSourceRequest(string value) : base(value)
    {
    }

    public static readonly RouterIntegrationStateV1FlowsSourceRequest Enabled = new("ENABLED");

    public static readonly RouterIntegrationStateV1FlowsSourceRequest Disabled = new("DISABLED");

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
