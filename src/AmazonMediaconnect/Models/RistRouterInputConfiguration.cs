using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record RistRouterInputConfiguration
{
    /// <summary>
    /// The port number used for the RIST protocol in the router input configuration.
    /// </summary>
    [JsonPropertyName("Port")]
    public required int Port { get; init; }

    /// <summary>
    /// The recovery latency in milliseconds for the RIST protocol in the router input configuration.
    /// </summary>
    [JsonPropertyName("RecoveryLatencyMilliseconds")]
    public required int RecoveryLatencyMilliseconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
