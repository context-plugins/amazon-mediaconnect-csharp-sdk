using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record TransportStream
{
    /// <summary>
    /// The number of channels in the audio stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Channels")]
    public int? Channels { get; init; }

    /// <summary>
    /// The codec used by the stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Codec")]
    public string? Codec { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Color")]
    public ColorInformation? Color { get; init; }

    /// <summary>
    /// The frame rate used by the video stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrameRate")]
    public string? FrameRate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrameResolution")]
    public FrameResolution? FrameResolution { get; init; }

    /// <summary>
    /// The Packet ID (PID) as it is reported in the Program Map Table.
    /// </summary>
    [JsonPropertyName("Pid")]
    public required int Pid { get; init; }

    /// <summary>
    /// The sample rate used by the audio stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SampleRate")]
    public int? SampleRate { get; init; }

    /// <summary>
    /// The sample bit size used by the audio stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SampleSize")]
    public int? SampleSize { get; init; }

    /// <summary>
    /// The Stream Type as it is reported in the Program Map Table.
    /// </summary>
    [JsonPropertyName("StreamType")]
    public required string StreamType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
