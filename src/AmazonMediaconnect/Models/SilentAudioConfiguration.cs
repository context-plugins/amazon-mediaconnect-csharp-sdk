using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record SilentAudioConfiguration
{
    /// <summary>
    /// Indicates whether silent audio detection is enabled or disabled.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateSilentAudioConfiguration State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of consecutive seconds of silence that MediaConnect must detect before it reports an issue.
    /// </summary>
    [JsonPropertyName("ThresholdSeconds")]
    public required int ThresholdSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
