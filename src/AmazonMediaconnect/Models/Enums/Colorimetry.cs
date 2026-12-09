using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The format used for the representation of color.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Colorimetry>))]
public sealed class Colorimetry : OpenStringEnum<Colorimetry>
{
    private Colorimetry(string value) : base(value)
    {
    }

    public static readonly Colorimetry Bt601 = new("BT601");

    public static readonly Colorimetry Bt709 = new("BT709");

    public static readonly Colorimetry Bt2020 = new("BT2020");

    public static readonly Colorimetry Bt2100 = new("BT2100");

    public static readonly Colorimetry St20651 = new("ST2065-1");

    public static readonly Colorimetry St20653 = new("ST2065-3");

    public static readonly Colorimetry Xyz = new("XYZ");

    public TResult Match<TResult>(Func<TResult> onBt601,
        Func<TResult> onBt709,
        Func<TResult> onBt2020,
        Func<TResult> onBt2100,
        Func<TResult> onSt20651,
        Func<TResult> onSt20653,
        Func<TResult> onXyz,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bt601 => onBt601(),
            _ when this == Bt709 => onBt709(),
            _ when this == Bt2020 => onBt2020(),
            _ when this == Bt2100 => onBt2100(),
            _ when this == St20651 => onSt20651(),
            _ when this == St20653 => onSt20653(),
            _ when this == Xyz => onXyz(),
            _ => otherwise(Value)
        };

    public void Match(Action onBt601,
        Action onBt709,
        Action onBt2020,
        Action onBt2100,
        Action onSt20651,
        Action onSt20653,
        Action onXyz,
        Action<string> otherwise)
    {
        if (this == Bt601) onBt601();
        else if (this == Bt709) onBt709();
        else if (this == Bt2020) onBt2020();
        else if (this == Bt2100) onBt2100();
        else if (this == St20651) onSt20651();
        else if (this == St20653) onSt20653();
        else if (this == Xyz) onXyz();
        else otherwise(Value);
    }
}
