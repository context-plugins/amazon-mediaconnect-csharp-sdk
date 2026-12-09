using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record AddEgressGatewayBridgeRequest
{
    /// <summary>
    /// The maximum expected bitrate (in bps) of the egress bridge.
    /// </summary>
    [JsonPropertyName("MaxBitrate")]
    public required int MaxBitrate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
