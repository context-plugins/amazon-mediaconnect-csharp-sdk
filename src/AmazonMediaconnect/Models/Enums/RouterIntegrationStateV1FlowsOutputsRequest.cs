using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates whether to enable or disable router integration for this flow output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RouterIntegrationStateV1FlowsOutputsRequest>))]
public sealed class RouterIntegrationStateV1FlowsOutputsRequest : OpenStringEnum<RouterIntegrationStateV1FlowsOutputsRequest>
{
    private RouterIntegrationStateV1FlowsOutputsRequest(string value) : base(value)
    {
    }

    public static readonly RouterIntegrationStateV1FlowsOutputsRequest Enabled = new("ENABLED");

    public static readonly RouterIntegrationStateV1FlowsOutputsRequest Disabled = new("DISABLED");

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
