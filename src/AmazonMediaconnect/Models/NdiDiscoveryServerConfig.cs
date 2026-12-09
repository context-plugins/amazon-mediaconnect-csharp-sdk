using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record NdiDiscoveryServerConfig
{
    /// <summary>
    /// The unique network address of the NDI discovery server.
    /// </summary>
    [JsonPropertyName("DiscoveryServerAddress")]
    public required string DiscoveryServerAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port for the NDI discovery server. Defaults to 5959 if a custom port isn't specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiscoveryServerPort")]
    public int? DiscoveryServerPort { get; init; }

    /// <summary>
    /// The identifier for the Virtual Private Cloud (VPC) network interface used by the flow.
    /// </summary>
    [JsonPropertyName("VpcInterfaceAdapter")]
    public required string VpcInterfaceAdapter
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
