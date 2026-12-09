using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of media stream.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MediaStreamType>))]
public sealed class MediaStreamType : OpenStringEnum<MediaStreamType>
{
    private MediaStreamType(string value) : base(value)
    {
    }

    public static readonly MediaStreamType Video = new("video");

    public static readonly MediaStreamType Audio = new("audio");

    public static readonly MediaStreamType AncillaryData = new("ancillary-data");

    public TResult Match<TResult>(Func<TResult> onVideo,
        Func<TResult> onAudio,
        Func<TResult> onAncillaryData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Video => onVideo(),
            _ when this == Audio => onAudio(),
            _ when this == AncillaryData => onAncillaryData(),
            _ => otherwise(Value)
        };

    public void Match(Action onVideo, Action onAudio, Action onAncillaryData, Action<string> otherwise)
    {
        if (this == Video) onVideo();
        else if (this == Audio) onAudio();
        else if (this == AncillaryData) onAncillaryData();
        else otherwise(Value);
    }
}
