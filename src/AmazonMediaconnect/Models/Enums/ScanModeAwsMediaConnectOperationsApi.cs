using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The method used to display video frames. Used when the streamType is Video.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanModeAwsMediaConnectOperationsApi>))]
public sealed class ScanModeAwsMediaConnectOperationsApi : OpenStringEnum<ScanModeAwsMediaConnectOperationsApi>
{
    private ScanModeAwsMediaConnectOperationsApi(string value) : base(value)
    {
    }

    public static readonly ScanModeAwsMediaConnectOperationsApi Progressive = new("progressive");

    public static readonly ScanModeAwsMediaConnectOperationsApi Interlace = new("interlace");

    public static readonly ScanModeAwsMediaConnectOperationsApi ProgressiveSegmentedFrame = new(
        "progressive-segmented-frame");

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
