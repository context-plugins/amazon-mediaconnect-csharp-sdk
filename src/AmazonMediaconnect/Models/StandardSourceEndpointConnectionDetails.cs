using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record StandardSourceEndpointConnectionDetails
{
    /// <summary>
    /// The IP address of the destination that receives the content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationIpAddress")]
    public string? DestinationIpAddress { get; init; }

    /// <summary>
    /// The port on the destination that receives the content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationIngestPort")]
    public int? DestinationIngestPort { get; init; }

    /// <summary>
    /// The type of decryption that the destination uses for the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationDecryptionType")]
    public DestinationDecryptionType? DestinationDecryptionType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationDecryptionConfiguration")]
    public EndpointEncryptionConfiguration? DestinationDecryptionConfiguration { get; init; }

    /// <summary>
    /// The type of the connected destination endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationEndpointType")]
    public DestinationEndpointType? DestinationEndpointType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
