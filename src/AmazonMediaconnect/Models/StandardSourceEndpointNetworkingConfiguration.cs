using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record StandardSourceEndpointNetworkingConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Public")]
    public PublicSourceEndpointNetworkingConfiguration? Public { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vpc")]
    public VpcSourceEndpointNetworkingConfiguration? Vpc { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
