using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record UpdateGatewayInstanceResponse
{
    /// <summary>
    /// The state of the instance. ACTIVE or INACTIVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BridgePlacement")]
    public BridgePlacementVariantSqvzeh? BridgePlacement { get; init; }

    /// <summary>
    /// The ARN of the instance that was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayInstanceArn")]
    public string? GatewayInstanceArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
