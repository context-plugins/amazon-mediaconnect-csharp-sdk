using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record ResourceSpecification
{
    /// <summary>
    /// The amount of outbound bandwidth that is discounted in the offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedBitrate")]
    public int? ReservedBitrate { get; init; }

    /// <summary>
    /// The type of resource and the unit that is being billed for.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("ResourceType")]
    public string ResourceType { get; private init; } = "Mbps_Outbound_Bandwidth";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
