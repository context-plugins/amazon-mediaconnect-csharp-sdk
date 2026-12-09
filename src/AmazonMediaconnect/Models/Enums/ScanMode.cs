using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of compression that was used to smooth the video’s appearance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanMode>))]
public sealed class ScanMode : OpenStringEnum<ScanMode>
{
    private ScanMode(string value) : base(value)
    {
    }

    public static readonly ScanMode Progressive = new("progressive");

    public static readonly ScanMode Interlace = new("interlace");

    public static readonly ScanMode ProgressiveSegmentedFrame = new("progressive-segmented-frame");

    public TResult Match<TResult>(Func<TResult> onProgressive,
        Func<TResult> onInterlace,
        Func<TResult> onProgressiveSegmentedFrame,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Progressive => onProgressive(),
            _ when this == Interlace => onInterlace(),
            _ when this == ProgressiveSegmentedFrame => onProgressiveSegmentedFrame(),
            _ => otherwise(Value)
        };

    public void Match(Action onProgressive,
        Action onInterlace,
        Action onProgressiveSegmentedFrame,
        Action<string> otherwise)
    {
        if (this == Progressive) onProgressive();
        else if (this == Interlace) onInterlace();
        else if (this == ProgressiveSegmentedFrame) onProgressiveSegmentedFrame();
        else otherwise(Value);
    }
}
