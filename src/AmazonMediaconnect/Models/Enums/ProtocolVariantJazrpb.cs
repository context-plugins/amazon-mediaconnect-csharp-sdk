using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The protocol to use for the output. Elemental MediaConnect no longer supports the Fujitsu QoS protocol. This reference is maintained for legacy purposes only.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolVariantJazrpb>))]
public sealed class ProtocolVariantJazrpb : OpenStringEnum<ProtocolVariantJazrpb>
{
    private ProtocolVariantJazrpb(string value) : base(value)
    {
    }

    public static readonly ProtocolVariantJazrpb ZixiPush = new("zixi-push");

    public static readonly ProtocolVariantJazrpb RtpFec = new("rtp-fec");

    public static readonly ProtocolVariantJazrpb Rtp = new("rtp");

    public static readonly ProtocolVariantJazrpb ZixiPull = new("zixi-pull");

    public static readonly ProtocolVariantJazrpb Rist = new("rist");

    public static readonly ProtocolVariantJazrpb St2110Jpegxs = new("st2110-jpegxs");

    public static readonly ProtocolVariantJazrpb Cdi = new("cdi");

    public static readonly ProtocolVariantJazrpb SrtListener = new("srt-listener");

    public static readonly ProtocolVariantJazrpb SrtCaller = new("srt-caller");

    public static readonly ProtocolVariantJazrpb FujitsuQos = new("fujitsu-qos");

    public static readonly ProtocolVariantJazrpb Udp = new("udp");

    public static readonly ProtocolVariantJazrpb NdiSpeedHq = new("ndi-speed-hq");

    public TResult Match<TResult>(Func<TResult> onZixiPush,
        Func<TResult> onRtpFec,
        Func<TResult> onRtp,
        Func<TResult> onZixiPull,
        Func<TResult> onRist,
        Func<TResult> onSt2110Jpegxs,
        Func<TResult> onCdi,
        Func<TResult> onSrtListener,
        Func<TResult> onSrtCaller,
        Func<TResult> onFujitsuQos,
        Func<TResult> onUdp,
        Func<TResult> onNdiSpeedHq,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ZixiPush => onZixiPush(),
            _ when this == RtpFec => onRtpFec(),
            _ when this == Rtp => onRtp(),
            _ when this == ZixiPull => onZixiPull(),
            _ when this == Rist => onRist(),
            _ when this == St2110Jpegxs => onSt2110Jpegxs(),
            _ when this == Cdi => onCdi(),
            _ when this == SrtListener => onSrtListener(),
            _ when this == SrtCaller => onSrtCaller(),
            _ when this == FujitsuQos => onFujitsuQos(),
            _ when this == Udp => onUdp(),
            _ when this == NdiSpeedHq => onNdiSpeedHq(),
            _ => otherwise(Value)
        };

    public void Match(Action onZixiPush,
        Action onRtpFec,
        Action onRtp,
        Action onZixiPull,
        Action onRist,
        Action onSt2110Jpegxs,
        Action onCdi,
        Action onSrtListener,
        Action onSrtCaller,
        Action onFujitsuQos,
        Action onUdp,
        Action onNdiSpeedHq,
        Action<string> otherwise)
    {
        if (this == ZixiPush) onZixiPush();
        else if (this == RtpFec) onRtpFec();
        else if (this == Rtp) onRtp();
        else if (this == ZixiPull) onZixiPull();
        else if (this == Rist) onRist();
        else if (this == St2110Jpegxs) onSt2110Jpegxs();
        else if (this == Cdi) onCdi();
        else if (this == SrtListener) onSrtListener();
        else if (this == SrtCaller) onSrtCaller();
        else if (this == FujitsuQos) onFujitsuQos();
        else if (this == Udp) onUdp();
        else if (this == NdiSpeedHq) onNdiSpeedHq();
        else otherwise(Value);
    }
}
