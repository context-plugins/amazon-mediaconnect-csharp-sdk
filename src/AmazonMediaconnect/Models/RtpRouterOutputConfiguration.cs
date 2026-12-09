using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record RtpRouterOutputConfiguration
{
    /// <summary>
    /// The destination IP address for the RTP protocol in the router output configuration.
    /// </summary>
    [JsonPropertyName("DestinationAddress")]
    public required string DestinationAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The destination port number for the RTP protocol in the router output configuration.
    /// </summary>
    [JsonPropertyName("DestinationPort")]
    public required int DestinationPort { get; init; }

    /// <summary>
    /// The state of forward error correction for the RTP protocol in the router output configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForwardErrorCorrection")]
    public ForwardErrorCorrectionRtpRouterOutputConfiguration? ForwardErrorCorrection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
