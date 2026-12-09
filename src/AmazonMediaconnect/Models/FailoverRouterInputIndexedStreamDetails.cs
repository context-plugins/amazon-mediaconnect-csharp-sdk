using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record FailoverRouterInputIndexedStreamDetails
{
    /// <summary>
    /// The index number (0 or 1) assigned to this source in the failover configuration.
    /// </summary>
    [JsonPropertyName("SourceIndex")]
    public required int SourceIndex { get; init; }

    /// <summary>
    /// The IP address of the source for this indexed stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceIpAddress")]
    public string? SourceIpAddress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
