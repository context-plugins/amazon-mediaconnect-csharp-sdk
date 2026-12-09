using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// An indication of whether the output is transmitting data or not.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputStatus>))]
public sealed class OutputStatus : OpenStringEnum<OutputStatus>
{
    private OutputStatus(string value) : base(value)
    {
    }

    public static readonly OutputStatus Enabled = new("ENABLED");

    public static readonly OutputStatus Disabled = new("DISABLED");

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
