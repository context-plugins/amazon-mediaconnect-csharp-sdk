using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record V1RouterInputRequestUpdateRouterInput
{
    /// <summary>
    /// The updated name for the router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configuration")]
    public RouterInputConfiguration? Configuration { get; init; }

    /// <summary>
    /// The updated maximum bitrate for the router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumBitrate")]
    public int? MaximumBitrate { get; init; }

    /// <summary>
    /// Specifies whether the router input can be assigned to outputs in different Regions. REGIONAL (default) - can be assigned only to outputs in the same Region. GLOBAL - can be assigned to outputs in any Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingScope")]
    public RoutingScopeV1RouterInputRequestUpdateRouterInput? RoutingScope { get; init; }

    /// <summary>
    /// The updated tier level for the router input. The tier sets the maximum bitrate, in Mbps, for the router input. Valid values include the following: INPUT_20 – 20 Mbps INPUT_50 – 50 Mbps INPUT_100 – 100 Mbps INPUT_250 – 250 Mbps INPUT_500 – 500 Mbps The 250 Mbps and 500 Mbps tiers are high-bitrate tiers that support TR-07 (JPEG XS) workflows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tier")]
    public TierV1RouterInputRequest? Tier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryption")]
    public RouterInputTransitEncryption? TransitEncryption { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceConfiguration")]
    public MaintenanceConfiguration? MaintenanceConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentQualityAnalysisConfiguration")]
    public RouterContentQualityAnalysisConfiguration? ContentQualityAnalysisConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
