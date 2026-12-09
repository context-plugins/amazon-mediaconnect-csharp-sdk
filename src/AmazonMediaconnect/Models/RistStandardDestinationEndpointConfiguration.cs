using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record RistStandardDestinationEndpointConfiguration
{
    /// <summary>
    /// The IP address on which the destination endpoint receives content.
    /// </summary>
    [JsonPropertyName("DestinationAddress")]
    public required string DestinationAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port on which the destination endpoint receives content. The valid range is 1024 to 65531.
    /// </summary>
    [JsonPropertyName("DestinationIngestPort")]
    public required int DestinationIngestPort { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
