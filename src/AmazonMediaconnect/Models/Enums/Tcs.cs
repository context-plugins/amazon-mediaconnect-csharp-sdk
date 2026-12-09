using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The transfer characteristic system (TCS) that is used in the video.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Tcs>))]
public sealed class Tcs : OpenStringEnum<Tcs>
{
    private Tcs(string value) : base(value)
    {
    }

    public static readonly Tcs Sdr = new("SDR");

    public static readonly Tcs Pq = new("PQ");

    public static readonly Tcs Hlg = new("HLG");

    public static readonly Tcs Linear = new("LINEAR");

    public static readonly Tcs Bt2100Linpq = new("BT2100LINPQ");

    public static readonly Tcs Bt2100Linhlg = new("BT2100LINHLG");

    public static readonly Tcs St20651 = new("ST2065-1");

    public static readonly Tcs St4281 = new("ST428-1");

    public static readonly Tcs Density = new("DENSITY");

    public TResult Match<TResult>(Func<TResult> onSdr,
        Func<TResult> onPq,
        Func<TResult> onHlg,
        Func<TResult> onLinear,
        Func<TResult> onBt2100Linpq,
        Func<TResult> onBt2100Linhlg,
        Func<TResult> onSt20651,
        Func<TResult> onSt4281,
        Func<TResult> onDensity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sdr => onSdr(),
            _ when this == Pq => onPq(),
            _ when this == Hlg => onHlg(),
            _ when this == Linear => onLinear(),
            _ when this == Bt2100Linpq => onBt2100Linpq(),
            _ when this == Bt2100Linhlg => onBt2100Linhlg(),
            _ when this == St20651 => onSt20651(),
            _ when this == St4281 => onSt4281(),
            _ when this == Density => onDensity(),
            _ => otherwise(Value)
        };

    public void Match(Action onSdr,
        Action onPq,
        Action onHlg,
        Action onLinear,
        Action onBt2100Linpq,
        Action onBt2100Linhlg,
        Action onSt20651,
        Action onSt4281,
        Action onDensity,
        Action<string> otherwise)
    {
        if (this == Sdr) onSdr();
        else if (this == Pq) onPq();
        else if (this == Hlg) onHlg();
        else if (this == Linear) onLinear();
        else if (this == Bt2100Linpq) onBt2100Linpq();
        else if (this == Bt2100Linhlg) onBt2100Linhlg();
        else if (this == St20651) onSt20651();
        else if (this == St4281) onSt4281();
        else if (this == Density) onDensity();
        else otherwise(Value);
    }
}
