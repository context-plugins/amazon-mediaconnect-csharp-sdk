using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record MediaStream
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public MediaStreamAttributes? Attributes { get; init; }

    /// <summary>
    /// The sample rate for the stream. This value is measured in Hz.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClockRate")]
    public int? ClockRate { get; init; }

    /// <summary>
    /// A description that can help you quickly identify what your media stream is used for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The format type number (sometimes referred to as RTP payload type) of the media stream. MediaConnect assigns this value to the media stream. For ST 2110 JPEG XS outputs, you need to provide this value to the receiver.
    /// </summary>
    [JsonPropertyName("Fmt")]
    public required int Fmt { get; init; }

    /// <summary>
    /// A unique identifier for the media stream.
    /// </summary>
    [JsonPropertyName("MediaStreamId")]
    public required int MediaStreamId { get; init; }

    /// <summary>
    /// A name that helps you distinguish one media stream from another.
    /// </summary>
    [JsonPropertyName("MediaStreamName")]
    public required string MediaStreamName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of media stream.
    /// </summary>
    [JsonPropertyName("MediaStreamType")]
    public required MediaStreamType MediaStreamType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resolution of the video.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoFormat")]
    public string? VideoFormat { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
