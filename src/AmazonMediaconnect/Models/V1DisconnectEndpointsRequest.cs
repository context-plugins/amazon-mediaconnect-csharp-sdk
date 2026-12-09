using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record V1DisconnectEndpointsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the source endpoint to disconnect.
    /// </summary>
    [JsonPropertyName("SourceEndpointArn")]
    public required string SourceEndpointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
