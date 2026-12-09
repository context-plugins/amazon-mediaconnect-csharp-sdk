using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The transfer characteristics that the video stream uses (for example, BT601, BT709, BT2100_PQ, or BT2100_HLG).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransferCharacteristics>))]
public sealed class TransferCharacteristics : OpenStringEnum<TransferCharacteristics>
{
    private TransferCharacteristics(string value) : base(value)
    {
    }

    public static readonly TransferCharacteristics Bt709 = new("BT709");

    public static readonly TransferCharacteristics Bt470M = new("BT470M");

    public static readonly TransferCharacteristics Bt470Bg = new("BT470BG");

    public static readonly TransferCharacteristics Bt601 = new("BT601");

    public static readonly TransferCharacteristics Smpte240M = new("SMPTE240M");

    public static readonly TransferCharacteristics Linear = new("LINEAR");

    public static readonly TransferCharacteristics Log100 = new("LOG100");

    public static readonly TransferCharacteristics Log316 = new("LOG316");

    public static readonly TransferCharacteristics Iec6196624 = new("IEC61966_2_4");

    public static readonly TransferCharacteristics Bt1361Ecg = new("BT1361_ECG");

    public static readonly TransferCharacteristics Iec6196621 = new("IEC61966_2_1");

    public static readonly TransferCharacteristics Bt202010 = new("BT2020_10");

    public static readonly TransferCharacteristics Bt202012 = new("BT2020_12");

    public static readonly TransferCharacteristics Bt2100Pq = new("BT2100_PQ");

    public static readonly TransferCharacteristics Smpte428 = new("SMPTE428");

    public static readonly TransferCharacteristics Bt2100Hlg = new("BT2100_HLG");

    public TResult Match<TResult>(Func<TResult> onBt709,
        Func<TResult> onBt470M,
        Func<TResult> onBt470Bg,
        Func<TResult> onBt601,
        Func<TResult> onSmpte240M,
        Func<TResult> onLinear,
        Func<TResult> onLog100,
        Func<TResult> onLog316,
        Func<TResult> onIec6196624,
        Func<TResult> onBt1361Ecg,
        Func<TResult> onIec6196621,
        Func<TResult> onBt202010,
        Func<TResult> onBt202012,
        Func<TResult> onBt2100Pq,
        Func<TResult> onSmpte428,
        Func<TResult> onBt2100Hlg,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bt709 => onBt709(),
            _ when this == Bt470M => onBt470M(),
            _ when this == Bt470Bg => onBt470Bg(),
            _ when this == Bt601 => onBt601(),
            _ when this == Smpte240M => onSmpte240M(),
            _ when this == Linear => onLinear(),
            _ when this == Log100 => onLog100(),
            _ when this == Log316 => onLog316(),
            _ when this == Iec6196624 => onIec6196624(),
            _ when this == Bt1361Ecg => onBt1361Ecg(),
            _ when this == Iec6196621 => onIec6196621(),
            _ when this == Bt202010 => onBt202010(),
            _ when this == Bt202012 => onBt202012(),
            _ when this == Bt2100Pq => onBt2100Pq(),
            _ when this == Smpte428 => onSmpte428(),
            _ when this == Bt2100Hlg => onBt2100Hlg(),
            _ => otherwise(Value)
        };

    public void Match(Action onBt709,
        Action onBt470M,
        Action onBt470Bg,
        Action onBt601,
        Action onSmpte240M,
        Action onLinear,
        Action onLog100,
        Action onLog316,
        Action onIec6196624,
        Action onBt1361Ecg,
        Action onIec6196621,
        Action onBt202010,
        Action onBt202012,
        Action onBt2100Pq,
        Action onSmpte428,
        Action onBt2100Hlg,
        Action<string> otherwise)
    {
        if (this == Bt709) onBt709();
        else if (this == Bt470M) onBt470M();
        else if (this == Bt470Bg) onBt470Bg();
        else if (this == Bt601) onBt601();
        else if (this == Smpte240M) onSmpte240M();
        else if (this == Linear) onLinear();
        else if (this == Log100) onLog100();
        else if (this == Log316) onLog316();
        else if (this == Iec6196624) onIec6196624();
        else if (this == Bt1361Ecg) onBt1361Ecg();
        else if (this == Iec6196621) onIec6196621();
        else if (this == Bt202010) onBt202010();
        else if (this == Bt202012) onBt202012();
        else if (this == Bt2100Pq) onBt2100Pq();
        else if (this == Smpte428) onSmpte428();
        else if (this == Bt2100Hlg) onBt2100Hlg();
        else otherwise(Value);
    }
}
