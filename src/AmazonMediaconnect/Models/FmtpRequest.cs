using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record FmtpRequest
{
    /// <summary>
    /// The format of the audio channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChannelOrder")]
    public string? ChannelOrder { get; init; }

    /// <summary>
    /// The format that is used for the representation of color.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Colorimetry")]
    public ColorimetryFmtpRequest? Colorimetry { get; init; }

    /// <summary>
    /// The frame rate for the video stream, in frames/second. For example: 60000/1001. If you specify a whole number, MediaConnect uses a ratio of N/1. For example, if you specify 60, MediaConnect uses 60/1 as the exactFramerate.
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
