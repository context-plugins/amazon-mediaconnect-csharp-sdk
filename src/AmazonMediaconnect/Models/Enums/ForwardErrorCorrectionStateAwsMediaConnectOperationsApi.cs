using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates whether forward error correction (FEC) is enabled for the source endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ForwardErrorCorrectionStateAwsMediaConnectOperationsApi>))]
public sealed class ForwardErrorCorrectionStateAwsMediaConnectOperationsApi : OpenStringEnum<ForwardErrorCorrectionStateAwsMediaConnectOperationsApi>
{
    private ForwardErrorCorrectionStateAwsMediaConnectOperationsApi(string value) : base(value)
    {
    }

    public static readonly ForwardErrorCorrectionStateAwsMediaConnectOperationsApi Enabled = new("ENABLED");

    public static readonly ForwardErrorCorrectionStateAwsMediaConnectOperationsApi Disabled = new("DISABLED");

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
