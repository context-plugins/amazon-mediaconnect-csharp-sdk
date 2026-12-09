using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record RistRouterOutputConfiguration
{
    /// <summary>
    /// The destination IP address for the RIST protocol in the router output configuration.
    /// </summary>
    [JsonPropertyName("DestinationAddress")]
    public required string DestinationAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The destination port number for the RIST protocol in the router output configuration.
    /// </summary>
    [JsonPropertyName("DestinationPort")]
    public required int DestinationPort { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
