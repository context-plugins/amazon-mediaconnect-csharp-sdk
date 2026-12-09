using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record PublicDestinationEndpointNetworkingConfigurationAllowRule
{
    /// <summary>
    /// The CIDR block that is allowed to connect to the destination endpoint, in CIDR notation.
    /// </summary>
    [JsonPropertyName("Cidr")]
    public required string Cidr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
