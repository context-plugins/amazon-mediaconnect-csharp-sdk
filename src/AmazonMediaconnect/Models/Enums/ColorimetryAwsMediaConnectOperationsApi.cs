using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The color primaries that the video stream uses (for example, BT709 or BT2020).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ColorimetryAwsMediaConnectOperationsApi>))]
public sealed class ColorimetryAwsMediaConnectOperationsApi : OpenStringEnum<ColorimetryAwsMediaConnectOperationsApi>
{
    private ColorimetryAwsMediaConnectOperationsApi(string value) : base(value)
    {
    }

    public static readonly ColorimetryAwsMediaConnectOperationsApi Bt709 = new("BT709");

    public static readonly ColorimetryAwsMediaConnectOperationsApi Bt470M = new("BT470M");

    public static readonly ColorimetryAwsMediaConnectOperationsApi Bt470Bg = new("BT470BG");

    public static readonly ColorimetryAwsMediaConnectOperationsApi Bt601 = new("BT601");

    public static readonly ColorimetryAwsMediaConnectOperationsApi Smpte240M = new("SMPTE240M");

    public static readonly ColorimetryAwsMediaConnectOperationsApi GenericFilm = new("GENERIC_FILM");

    public static readonly ColorimetryAwsMediaConnectOperationsApi Bt2020 = new("BT2020");

    public static readonly ColorimetryAwsMediaConnectOperationsApi Smpte428 = new("SMPTE428");

    public static readonly ColorimetryAwsMediaConnectOperationsApi Smpte431 = new("SMPTE431");

    public static readonly ColorimetryAwsMediaConnectOperationsApi Smpte432 = new("SMPTE432");

    public TResult Match<TResult>(Func<TResult> onBt709,
        Func<TResult> onBt470M,
        Func<TResult> onBt470Bg,
        Func<TResult> onBt601,
        Func<TResult> onSmpte240M,
        Func<TResult> onGenericFilm,
        Func<TResult> onBt2020,
        Func<TResult> onSmpte428,
        Func<TResult> onSmpte431,
        Func<TResult> onSmpte432,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bt709 => onBt709(),
            _ when this == Bt470M => onBt470M(),
            _ when this == Bt470Bg => onBt470Bg(),
            _ when this == Bt601 => onBt601(),
            _ when this == Smpte240M => onSmpte240M(),
            _ when this == GenericFilm => onGenericFilm(),
            _ when this == Bt2020 => onBt2020(),
            _ when this == Smpte428 => onSmpte428(),
            _ when this == Smpte431 => onSmpte431(),
            _ when this == Smpte432 => onSmpte432(),
            _ => otherwise(Value)
        };

    public void Match(Action onBt709,
        Action onBt470M,
        Action onBt470Bg,
        Action onBt601,
        Action onSmpte240M,
        Action onGenericFilm,
        Action onBt2020,
        Action onSmpte428,
        Action onSmpte431,
        Action onSmpte432,
        Action<string> otherwise)
    {
        if (this == Bt709) onBt709();
        else if (this == Bt470M) onBt470M();
        else if (this == Bt470Bg) onBt470Bg();
        else if (this == Bt601) onBt601();
        else if (this == Smpte240M) onSmpte240M();
        else if (this == GenericFilm) onGenericFilm();
        else if (this == Bt2020) onBt2020();
        else if (this == Smpte428) onSmpte428();
        else if (this == Smpte431) onSmpte431();
        else if (this == Smpte432) onSmpte432();
        else otherwise(Value);
    }
}
