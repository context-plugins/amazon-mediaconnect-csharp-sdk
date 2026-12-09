using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The protocol used by the standard router output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolStandardRouterOutputConfiguration>))]
public sealed class ProtocolStandardRouterOutputConfiguration : OpenStringEnum<ProtocolStandardRouterOutputConfiguration>
{
    private ProtocolStandardRouterOutputConfiguration(string value) : base(value)
    {
    }

    public static readonly ProtocolStandardRouterOutputConfiguration Rtp = new("RTP");

    public static readonly ProtocolStandardRouterOutputConfiguration Rist = new("RIST");

    public static readonly ProtocolStandardRouterOutputConfiguration SrtCaller = new("SRT_CALLER");

    public static readonly ProtocolStandardRouterOutputConfiguration SrtListener = new("SRT_LISTENER");

    public static readonly ProtocolStandardRouterOutputConfiguration RtmpPush = new("RTMP_PUSH");

    public TResult Match<TResult>(Func<TResult> onRtp,
        Func<TResult> onRist,
        Func<TResult> onSrtCaller,
        Func<TResult> onSrtListener,
        Func<TResult> onRtmpPush,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rtp => onRtp(),
            _ when this == Rist => onRist(),
            _ when this == SrtCaller => onSrtCaller(),
            _ when this == SrtListener => onSrtListener(),
            _ when this == RtmpPush => onRtmpPush(),
            _ => otherwise(Value)
        };

    public void Match(Action onRtp,
        Action onRist,
        Action onSrtCaller,
        Action onSrtListener,
        Action onRtmpPush,
        Action<string> otherwise)
    {
        if (this == Rtp) onRtp();
        else if (this == Rist) onRist();
        else if (this == SrtCaller) onSrtCaller();
        else if (this == SrtListener) onSrtListener();
        else if (this == RtmpPush) onRtmpPush();
        else otherwise(Value);
    }
}
