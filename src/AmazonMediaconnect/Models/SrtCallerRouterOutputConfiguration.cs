using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record SrtCallerRouterOutputConfiguration
{
    /// <summary>
    /// The destination IP address for the SRT protocol in caller mode.
    /// </summary>
    [JsonPropertyName("DestinationAddress")]
    public required string DestinationAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The destination port number for the SRT protocol in caller mode.
    /// </summary>
    [JsonPropertyName("DestinationPort")]
    public required int DestinationPort { get; init; }

    /// <summary>
    /// The minimum latency in milliseconds for the SRT protocol in caller mode.
    /// </summary>
    [JsonPropertyName("MinimumLatencyMilliseconds")]
    public required int MinimumLatencyMilliseconds { get; init; }

    /// <summary>
    /// The stream ID for the SRT protocol in caller mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamId")]
    public string? StreamId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionConfiguration")]
    public SrtEncryptionConfiguration? EncryptionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
