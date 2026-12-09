using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// An indication of whether the new output should be enabled or disabled as soon as it is created. If you don't specify the outputStatus field in your request, MediaConnect sets it to ENABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputStatusAddOutputRequest>))]
public sealed class OutputStatusAddOutputRequest : OpenStringEnum<OutputStatusAddOutputRequest>
{
    private OutputStatusAddOutputRequest(string value) : base(value)
    {
    }

    public static readonly OutputStatusAddOutputRequest Enabled = new("ENABLED");

    public static readonly OutputStatusAddOutputRequest Disabled = new("DISABLED");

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
