using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record BridgeNetworkOutput
{
    /// <summary>
    /// The network output IP address.
    /// </summary>
    [JsonPropertyName("IpAddress")]
    public required string IpAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network output name.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network output's gateway network name.
    /// </summary>
    [JsonPropertyName("NetworkName")]
    public required string NetworkName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network output's port.
    /// </summary>
    [JsonPropertyName("Port")]
    public required int Port { get; init; }

    /// <summary>
    /// The network output protocol. Elemental MediaConnect no longer supports the Fujitsu QoS protocol. This reference is maintained for legacy purposes only.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public required Protocol Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network output TTL.
    /// </summary>
    [JsonPropertyName("Ttl")]
    public required int Ttl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
