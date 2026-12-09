using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The state of forward error correction for the RTP protocol in the router output configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ForwardErrorCorrectionRtpRouterOutputConfiguration>))]
public sealed class ForwardErrorCorrectionRtpRouterOutputConfiguration : OpenStringEnum<ForwardErrorCorrectionRtpRouterOutputConfiguration>
{
    private ForwardErrorCorrectionRtpRouterOutputConfiguration(string value) : base(value)
    {
    }

    public static readonly ForwardErrorCorrectionRtpRouterOutputConfiguration Enabled = new("ENABLED");

    public static readonly ForwardErrorCorrectionRtpRouterOutputConfiguration Disabled = new("DISABLED");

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
