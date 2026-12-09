using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record NdiMediaStreamInfo
{
    /// <summary>
    /// The type of media stream (for example, Video or Audio).
    /// </summary>
    [JsonPropertyName("StreamType")]
    public required string StreamType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The codec used for the media stream. For NDI sources, use speed-hq.
    /// </summary>
    [JsonPropertyName("Codec")]
    public required string Codec
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for the media stream.
    /// </summary>
    [JsonPropertyName("StreamId")]
    public required int StreamId { get; init; }

    /// <summary>
    /// The method used to display video frames. Used when the streamType is Video.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanMode")]
    public ScanModeAwsMediaConnectOperationsApi? ScanMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Color")]
    public ColorInformation? Color { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrameResolution")]
    public FrameResolution? FrameResolution { get; init; }

    /// <summary>
    /// The number of video frames displayed per second. Used when the streamType is Video.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrameRate")]
    public string? FrameRate { get; init; }

    /// <summary>
    /// The number of audio channels in the stream. Used when the streamType is Audio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Channels")]
    public int? Channels { get; init; }

    /// <summary>
    /// The number of audio samples captured per second, measured in kilohertz (kHz). Used when the streamType is Audio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SampleRate")]
    public int? SampleRate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
