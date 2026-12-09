using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The state of forward error correction for the RTP protocol in the router input configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ForwardErrorCorrection>))]
public sealed class ForwardErrorCorrection : OpenStringEnum<ForwardErrorCorrection>
{
    private ForwardErrorCorrection(string value) : base(value)
    {
    }

    public static readonly ForwardErrorCorrection Enabled = new("ENABLED");

    public static readonly ForwardErrorCorrection Disabled = new("DISABLED");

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
