using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record RtpStandardDestinationEndpointConfiguration
{
    /// <summary>
    /// The IP address on which the destination endpoint receives content.
    /// </summary>
    [JsonPropertyName("DestinationAddress")]
    public required string DestinationAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port on which the destination endpoint receives content. The valid range is 1024 to 65531.
    /// </summary>
    [JsonPropertyName("DestinationIngestPort")]
    public required int DestinationIngestPort { get; init; }

    /// <summary>
    /// Indicates whether forward error correction (FEC) is enabled for the destination endpoint.
    /// </summary>
    [JsonPropertyName("ForwardErrorCorrectionState")]
    public required ForwardErrorCorrectionState ForwardErrorCorrectionState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
