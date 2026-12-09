using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The protocol used by the standard router input.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolAwsMediaConnectOperationsApi>))]
public sealed class ProtocolAwsMediaConnectOperationsApi : OpenStringEnum<ProtocolAwsMediaConnectOperationsApi>
{
    private ProtocolAwsMediaConnectOperationsApi(string value) : base(value)
    {
    }

    public static readonly ProtocolAwsMediaConnectOperationsApi Rtp = new("RTP");

    public static readonly ProtocolAwsMediaConnectOperationsApi Rist = new("RIST");

    public static readonly ProtocolAwsMediaConnectOperationsApi SrtCaller = new("SRT_CALLER");

    public static readonly ProtocolAwsMediaConnectOperationsApi SrtListener = new("SRT_LISTENER");

    public TResult Match<TResult>(Func<TResult> onRtp,
        Func<TResult> onRist,
        Func<TResult> onSrtCaller,
        Func<TResult> onSrtListener,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rtp => onRtp(),
            _ when this == Rist => onRist(),
            _ when this == SrtCaller => onSrtCaller(),
            _ when this == SrtListener => onSrtListener(),
            _ => otherwise(Value)
        };

    public void Match(Action onRtp, Action onRist, Action onSrtCaller, Action onSrtListener, Action<string> otherwise)
    {
        if (this == Rtp) onRtp();
        else if (this == Rist) onRist();
        else if (this == SrtCaller) onSrtCaller();
        else if (this == SrtListener) onSrtListener();
        else otherwise(Value);
    }
}
