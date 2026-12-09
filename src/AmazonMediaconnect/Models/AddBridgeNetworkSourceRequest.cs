using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record AddBridgeNetworkSourceRequest
{
    /// <summary>
    /// The network source multicast IP.
    /// </summary>
    [JsonPropertyName("MulticastIp")]
    public required string MulticastIp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MulticastSourceSettings")]
    public MulticastSourceSettings? MulticastSourceSettings { get; init; }

    /// <summary>
    /// The name of the network source. This name is used to reference the source and must be unique among sources in this bridge.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network source's gateway network name.
    /// </summary>
    [JsonPropertyName("NetworkName")]
    public required string NetworkName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network source port.
    /// </summary>
    [JsonPropertyName("Port")]
    public required int Port { get; init; }

    /// <summary>
    /// The network source protocol. Elemental MediaConnect no longer supports the Fujitsu QoS protocol. This reference is maintained for legacy purposes only.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public required ProtocolVariantLawsjt Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
