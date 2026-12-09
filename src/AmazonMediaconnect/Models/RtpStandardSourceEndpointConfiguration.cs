using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record RtpStandardSourceEndpointConfiguration
{
    /// <summary>
    /// The port on the destination that receives the content. The valid range is 3000 to 30000.
    /// </summary>
    [JsonPropertyName("DestinationIngestPort")]
    public required int DestinationIngestPort { get; init; }

    /// <summary>
    /// Indicates whether forward error correction (FEC) is enabled for the source endpoint.
    /// </summary>
    [JsonPropertyName("ForwardErrorCorrectionState")]
    public required ForwardErrorCorrectionStateAwsMediaConnectOperationsApi ForwardErrorCorrectionState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
