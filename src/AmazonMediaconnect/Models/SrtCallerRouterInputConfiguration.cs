using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record SrtCallerRouterInputConfiguration
{
    /// <summary>
    /// The source IP address for the SRT protocol in caller mode.
    /// </summary>
    [JsonPropertyName("SourceAddress")]
    public required string SourceAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source port number for the SRT protocol in caller mode.
    /// </summary>
    [JsonPropertyName("SourcePort")]
    public required int SourcePort { get; init; }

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
    [JsonPropertyName("DecryptionConfiguration")]
    public SrtDecryptionConfiguration? DecryptionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
