using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates whether forward error correction (FEC) is enabled for the destination endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ForwardErrorCorrectionState>))]
public sealed class ForwardErrorCorrectionState : OpenStringEnum<ForwardErrorCorrectionState>
{
    private ForwardErrorCorrectionState(string value) : base(value)
    {
    }

    public static readonly ForwardErrorCorrectionState Enabled = new("ENABLED");

    public static readonly ForwardErrorCorrectionState Disabled = new("DISABLED");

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
