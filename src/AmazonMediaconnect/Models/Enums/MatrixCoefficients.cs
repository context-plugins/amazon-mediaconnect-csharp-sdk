using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The YCbCr matrix coefficients that the video stream uses (for example, BT709 or BT2020_NCL).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MatrixCoefficients>))]
public sealed class MatrixCoefficients : OpenStringEnum<MatrixCoefficients>
{
    private MatrixCoefficients(string value) : base(value)
    {
    }

    public static readonly MatrixCoefficients Identity = new("IDENTITY");

    public static readonly MatrixCoefficients Bt709 = new("BT709");

    public static readonly MatrixCoefficients Fcc = new("FCC");

    public static readonly MatrixCoefficients Bt470Bg = new("BT470BG");

    public static readonly MatrixCoefficients Bt601 = new("BT601");

    public static readonly MatrixCoefficients Smpte240M = new("SMPTE240M");

    public static readonly MatrixCoefficients Ycgco = new("YCGCO");

    public static readonly MatrixCoefficients Bt2020Ncl = new("BT2020_NCL");

    public static readonly MatrixCoefficients Bt2020Cl = new("BT2020_CL");

    public static readonly MatrixCoefficients Smpte2085 = new("SMPTE2085");

    public static readonly MatrixCoefficients ChromaticityDerivedNcl = new("CHROMATICITY_DERIVED_NCL");

    public static readonly MatrixCoefficients ChromaticityDerivedCl = new("CHROMATICITY_DERIVED_CL");

    public static readonly MatrixCoefficients Bt2100Ictcp = new("BT2100_ICTCP");

    public static readonly MatrixCoefficients IptC2 = new("IPT_C2");

    public TResult Match<TResult>(Func<TResult> onIdentity,
        Func<TResult> onBt709,
        Func<TResult> onFcc,
        Func<TResult> onBt470Bg,
        Func<TResult> onBt601,
        Func<TResult> onSmpte240M,
        Func<TResult> onYcgco,
        Func<TResult> onBt2020Ncl,
        Func<TResult> onBt2020Cl,
        Func<TResult> onSmpte2085,
        Func<TResult> onChromaticityDerivedNcl,
        Func<TResult> onChromaticityDerivedCl,
        Func<TResult> onBt2100Ictcp,
        Func<TResult> onIptC2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Identity => onIdentity(),
            _ when this == Bt709 => onBt709(),
            _ when this == Fcc => onFcc(),
            _ when this == Bt470Bg => onBt470Bg(),
            _ when this == Bt601 => onBt601(),
            _ when this == Smpte240M => onSmpte240M(),
            _ when this == Ycgco => onYcgco(),
            _ when this == Bt2020Ncl => onBt2020Ncl(),
            _ when this == Bt2020Cl => onBt2020Cl(),
            _ when this == Smpte2085 => onSmpte2085(),
            _ when this == ChromaticityDerivedNcl => onChromaticityDerivedNcl(),
            _ when this == ChromaticityDerivedCl => onChromaticityDerivedCl(),
            _ when this == Bt2100Ictcp => onBt2100Ictcp(),
            _ when this == IptC2 => onIptC2(),
            _ => otherwise(Value)
        };

    public void Match(Action onIdentity,
        Action onBt709,
        Action onFcc,
        Action onBt470Bg,
        Action onBt601,
        Action onSmpte240M,
        Action onYcgco,
        Action onBt2020Ncl,
        Action onBt2020Cl,
        Action onSmpte2085,
        Action onChromaticityDerivedNcl,
        Action onChromaticityDerivedCl,
        Action onBt2100Ictcp,
        Action onIptC2,
        Action<string> otherwise)
    {
        if (this == Identity) onIdentity();
        else if (this == Bt709) onBt709();
        else if (this == Fcc) onFcc();
        else if (this == Bt470Bg) onBt470Bg();
        else if (this == Bt601) onBt601();
        else if (this == Smpte240M) onSmpte240M();
        else if (this == Ycgco) onYcgco();
        else if (this == Bt2020Ncl) onBt2020Ncl();
        else if (this == Bt2020Cl) onBt2020Cl();
        else if (this == Smpte2085) onSmpte2085();
        else if (this == ChromaticityDerivedNcl) onChromaticityDerivedNcl();
        else if (this == ChromaticityDerivedCl) onChromaticityDerivedCl();
        else if (this == Bt2100Ictcp) onBt2100Ictcp();
        else if (this == IptC2) onIptC2();
        else otherwise(Value);
    }
}
