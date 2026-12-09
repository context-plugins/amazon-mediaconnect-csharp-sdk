using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record AddIngressGatewayBridgeRequest
{
    /// <summary>
    /// The maximum expected bitrate (in bps) of the ingress bridge.
    /// </summary>
    [JsonPropertyName("MaxBitrate")]
    public required int MaxBitrate { get; init; }

    /// <summary>
    /// The maximum number of expected outputs on the ingress bridge.
    /// </summary>
    [JsonPropertyName("MaxOutputs")]
    public required int MaxOutputs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
