using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record UpdateIngressGatewayBridgeRequest
{
    /// <summary>
    /// The maximum expected bitrate (in bps).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxBitrate")]
    public int? MaxBitrate { get; init; }

    /// <summary>
    /// The maximum number of expected outputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxOutputs")]
    public int? MaxOutputs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
