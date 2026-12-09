using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record InputConfigurationRequest
{
    /// <summary>
    /// The port that you want the flow to listen on for an incoming media stream.
    /// </summary>
    [JsonPropertyName("InputPort")]
    public required int InputPort { get; init; }

    [JsonPropertyName("Interface")]
    public required InterfaceRequest Interface
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
