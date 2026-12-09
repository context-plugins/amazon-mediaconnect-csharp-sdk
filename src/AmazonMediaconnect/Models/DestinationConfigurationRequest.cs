using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record DestinationConfigurationRequest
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
    public required InterfaceRequest Interface
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
