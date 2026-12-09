using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// An indication of whether the output should transmit data or not. If you don't specify the outputStatus field in your request, MediaConnect leaves the value unchanged.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputStatusV1FlowsOutputsRequest>))]
public sealed class OutputStatusV1FlowsOutputsRequest : OpenStringEnum<OutputStatusV1FlowsOutputsRequest>
{
    private OutputStatusV1FlowsOutputsRequest(string value) : base(value)
    {
    }

    public static readonly OutputStatusV1FlowsOutputsRequest Enabled = new("ENABLED");

    public static readonly OutputStatusV1FlowsOutputsRequest Disabled = new("DISABLED");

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
