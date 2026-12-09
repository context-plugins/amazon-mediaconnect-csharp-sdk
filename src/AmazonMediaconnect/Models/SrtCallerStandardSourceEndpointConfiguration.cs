using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record SrtCallerStandardSourceEndpointConfiguration
{
    /// <summary>
    /// The port on which the destination listens for the connection. The valid range is 3000 to 30000.
    /// </summary>
    [JsonPropertyName("DestinationIngestPort")]
    public required int DestinationIngestPort { get; init; }

    /// <summary>
    /// The minimum latency, in milliseconds, for the SRT connection. The valid range is 10 to 10000.
    /// </summary>
    [JsonPropertyName("MinimumLatencyMilliseconds")]
    public required int MinimumLatencyMilliseconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionPassphrase")]
    public EndpointEncryptionSecretConfiguration? EncryptionPassphrase { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
