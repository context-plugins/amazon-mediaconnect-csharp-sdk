using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record Fmtp
{
    /// <summary>
    /// The format of the audio channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChannelOrder")]
    public string? ChannelOrder { get; init; }

    /// <summary>
    /// The format used for the representation of color.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Colorimetry")]
    public Colorimetry? Colorimetry { get; init; }

    /// <summary>
    /// The frame rate for the video stream, in frames/second. For example: 60000/1001.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExactFramerate")]
    public string? ExactFramerate { get; init; }

    /// <summary>
    /// The pixel aspect ratio (PAR) of the video.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Par")]
    public string? Par { get; init; }

    /// <summary>
    /// The encoding range of the video.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Range")]
    public RangeEnum? Range { get; init; }

    /// <summary>
    /// The type of compression that was used to smooth the video’s appearance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanMode")]
    public ScanMode? ScanMode { get; init; }

    /// <summary>
    /// The transfer characteristic system (TCS) that is used in the video.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tcs")]
    public Tcs? Tcs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
