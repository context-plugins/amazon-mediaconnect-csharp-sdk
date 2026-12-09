using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record RistStandardSourceEndpointConfiguration
{
    /// <summary>
    /// The port on the destination that receives the content. The valid range is 3000 to 30000.
    /// </summary>
    [JsonPropertyName("DestinationIngestPort")]
    public required int DestinationIngestPort { get; init; }

    /// <summary>
    /// The amount of time, in milliseconds, that the source endpoint allows for recovering lost packets. The valid range is 10 to 10000.
    /// </summary>
    [JsonPropertyName("RecoveryLatencyMilliseconds")]
    public required int RecoveryLatencyMilliseconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
