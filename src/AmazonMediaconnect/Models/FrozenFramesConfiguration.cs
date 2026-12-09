using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record FrozenFramesConfiguration
{
    /// <summary>
    /// Indicates whether frozen frames detection is enabled or disabled.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateFrozenFramesConfiguration State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of consecutive seconds of a frozen frame that MediaConnect must detect before it reports an issue.
    /// </summary>
    [JsonPropertyName("ThresholdSeconds")]
    public required int ThresholdSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
