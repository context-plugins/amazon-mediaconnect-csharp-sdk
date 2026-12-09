using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record InputConfiguration
{
    /// <summary>
    /// The IP address that the flow listens on for incoming content for a media stream.
    /// </summary>
    [JsonPropertyName("InputIp")]
    public required string InputIp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port that the flow listens on for an incoming media stream.
    /// </summary>
    [JsonPropertyName("InputPort")]
    public required int InputPort { get; init; }

    [JsonPropertyName("Interface")]
    public required Interface Interface
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
