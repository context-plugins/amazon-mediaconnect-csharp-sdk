using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record SrtListenerStandardSourceEndpointConfiguration
{
    /// <summary>
    /// The port that the source endpoint listens on for incoming connections. The valid range is 1024 to 65535.
    /// </summary>
    [JsonPropertyName("SourceListenerPort")]
    public required int SourceListenerPort { get; init; }

    /// <summary>
    /// The IP address that the source endpoint listens on for incoming connections.
    /// </summary>
    [JsonPropertyName("SourceAddress")]
    public required string SourceAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
