using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record SrtListenerRouterInputConfiguration
{
    /// <summary>
    /// The port number for the SRT protocol in listener mode.
    /// </summary>
    [JsonPropertyName("Port")]
    public required int Port { get; init; }

    /// <summary>
    /// The minimum latency in milliseconds for the SRT protocol in listener mode.
    /// </summary>
    [JsonPropertyName("MinimumLatencyMilliseconds")]
    public required int MinimumLatencyMilliseconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DecryptionConfiguration")]
    public SrtDecryptionConfiguration? DecryptionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
