using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record V1ConnectEndpointsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the source endpoint to connect.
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
