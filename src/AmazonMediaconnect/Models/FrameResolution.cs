using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record FrameResolution
{
    /// <summary>
    /// The number of pixels in the height of the video frame.
    /// </summary>
    [JsonPropertyName("FrameHeight")]
    public required int FrameHeight { get; init; }

    /// <summary>
    /// The number of pixels in the width of the video frame.
    /// </summary>
    [JsonPropertyName("FrameWidth")]
    public required int FrameWidth { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
