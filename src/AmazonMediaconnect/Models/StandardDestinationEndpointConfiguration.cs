using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record StandardDestinationEndpointConfiguration
{
    /// <summary>
    /// The name of the destination endpoint.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("DestinationNetworkingConfiguration")]
    public required StandardDestinationEndpointNetworkingConfiguration DestinationNetworkingConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("ProtocolConfiguration")]
    public required StandardDestinationEndpointProtocolConfiguration ProtocolConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The networking type of the destination endpoint. Valid values include the following: PUBLIC – The destination endpoint is publicly accessible. VPC – The destination endpoint is in a virtual private cloud (VPC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationNetworkingType")]
    public DestinationNetworkingType? DestinationNetworkingType { get; init; }

    /// <summary>
    /// The protocol used by the destination endpoint. Valid values include the following: RTP – Real-time Transport Protocol. RIST – Reliable Internet Stream Transport. SRT_CALLER – Secure Reliable Transport (SRT) in caller mode. SRT_LISTENER – Secure Reliable Transport (SRT) in listener mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public ProtocolAwsMediaConnectDestinationendpointApi? Protocol { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
