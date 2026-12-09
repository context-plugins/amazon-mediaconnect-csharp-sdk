using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The protocol used by the destination endpoint. Valid values include the following: RTP – Real-time Transport Protocol. RIST – Reliable Internet Stream Transport. SRT_CALLER – Secure Reliable Transport (SRT) in caller mode. SRT_LISTENER – Secure Reliable Transport (SRT) in listener mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolAwsMediaConnectDestinationendpointApi>))]
public sealed class ProtocolAwsMediaConnectDestinationendpointApi : OpenStringEnum<ProtocolAwsMediaConnectDestinationendpointApi>
{
    private ProtocolAwsMediaConnectDestinationendpointApi(string value) : base(value)
    {
    }

    public static readonly ProtocolAwsMediaConnectDestinationendpointApi Rtp = new("RTP");

    public static readonly ProtocolAwsMediaConnectDestinationendpointApi Rist = new("RIST");

    public static readonly ProtocolAwsMediaConnectDestinationendpointApi SrtCaller = new("SRT_CALLER");

    public static readonly ProtocolAwsMediaConnectDestinationendpointApi SrtListener = new("SRT_LISTENER");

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
