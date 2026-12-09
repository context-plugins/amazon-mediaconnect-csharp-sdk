using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record DestinationConfiguration
{
    /// <summary>
    /// The IP address where you want MediaConnect to send contents of the media stream.
    /// </summary>
    [JsonPropertyName("DestinationIp")]
    public required string DestinationIp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port that you want MediaConnect to use when it distributes the media stream to the output.
    /// </summary>
    [JsonPropertyName("DestinationPort")]
    public required int DestinationPort { get; init; }

    [JsonPropertyName("Interface")]
    public required Interface Interface
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IP address that the receiver requires in order to establish a connection with the flow. This value is represented by the elastic network interface IP address of the VPC. This field applies only to outputs that use the CDI or ST 2110 JPEG XS or protocol.
    /// </summary>
    [JsonPropertyName("OutboundIp")]
    public required string OutboundIp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
