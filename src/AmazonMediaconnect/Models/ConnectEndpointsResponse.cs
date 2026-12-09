using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record ConnectEndpointsResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connected destination endpoint.
    /// </summary>
    [JsonPropertyName("DestinationEndpointArn")]
    public required string DestinationEndpointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the connected destination endpoint.
    /// </summary>
    [JsonPropertyName("DestinationEndpointName")]
    public required string DestinationEndpointName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the connected source endpoint.
    /// </summary>
    [JsonPropertyName("SourceEndpointArn")]
    public required string SourceEndpointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the connected source endpoint.
    /// </summary>
    [JsonPropertyName("SourceEndpointName")]
    public required string SourceEndpointName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
