using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record MediaLiveChannelRouterInputConfiguration
{
    /// <summary>
    /// The ARN of the MediaLive channel to connect to this router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaLiveChannelArn")]
    public string? MediaLiveChannelArn { get; init; }

    /// <summary>
    /// The index of the MediaLive pipeline to connect to this router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaLivePipelineId")]
    public MediaLivePipelineId? MediaLivePipelineId { get; init; }

    /// <summary>
    /// The name of the MediaLive channel output to connect to this router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaLiveChannelOutputName")]
    public string? MediaLiveChannelOutputName { get; init; }

    [JsonPropertyName("SourceTransitDecryption")]
    public required MediaLiveTransitEncryption SourceTransitDecryption
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
