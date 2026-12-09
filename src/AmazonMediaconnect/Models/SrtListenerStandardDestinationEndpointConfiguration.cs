using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record SrtListenerStandardDestinationEndpointConfiguration
{
    /// <summary>
    /// The IP address on which the destination endpoint listens for incoming connections.
    /// </summary>
    [JsonPropertyName("DestinationAddress")]
    public required string DestinationAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port on which the destination endpoint listens for incoming connections. The valid range is 0 to 65531.
    /// </summary>
    [JsonPropertyName("DestinationIngestPort")]
    public required int DestinationIngestPort { get; init; }

    /// <summary>
    /// The minimum latency, in milliseconds, for the SRT connection. The valid range is 10 to 10000.
    /// </summary>
    [JsonPropertyName("MinimumLatencyMilliseconds")]
    public required int MinimumLatencyMilliseconds { get; init; }

    /// <summary>
    /// The stream ID that identifies the content for the SRT connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamId")]
    public string? StreamId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionPassphrase")]
    public EndpointEncryptionSecretConfiguration? EncryptionPassphrase { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
