using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record MediaLiveInputRouterOutputConfigurationAwsMediaConnectRouteroutputApi
{
    /// <summary>
    /// The ARN of the MediaLive input to connect to this router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaLiveInputArn")]
    public string? MediaLiveInputArn { get; init; }

    /// <summary>
    /// The index of the MediaLive pipeline to connect to this router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaLivePipelineId")]
    public MediaLivePipelineIdMediaLiveInputRouterOutputConfiguration? MediaLivePipelineId { get; init; }

    [JsonPropertyName("DestinationTransitEncryption")]
    public required MediaLiveTransitEncryptionAwsMediaConnectRouteroutputApi DestinationTransitEncryption
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
