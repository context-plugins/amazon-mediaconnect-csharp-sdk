using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record StandardDestinationEndpointConnectionDetails
{
    /// <summary>
    /// The IP address of the source that is connected to the destination endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceIpAddress")]
    public string? SourceIpAddress { get; init; }

    /// <summary>
    /// The port on which the source listens for the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceListenerPort")]
    public int? SourceListenerPort { get; init; }

    /// <summary>
    /// The type of encryption that the source uses for the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceEncryptionType")]
    public SourceEncryptionType? SourceEncryptionType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceEncryptionConfiguration")]
    public EndpointEncryptionConfiguration? SourceEncryptionConfiguration { get; init; }

    /// <summary>
    /// The type of the connected source endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceEndpointType")]
    public SourceEndpointType? SourceEndpointType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
