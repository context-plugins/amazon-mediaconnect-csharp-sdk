using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record StandardSourceEndpointProtocolConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rist")]
    public RistStandardSourceEndpointConfiguration? Rist { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SrtListener")]
    public SrtListenerStandardSourceEndpointConfiguration? SrtListener { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SrtCaller")]
    public SrtCallerStandardSourceEndpointConfiguration? SrtCaller { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rtp")]
    public RtpStandardSourceEndpointConfiguration? Rtp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
