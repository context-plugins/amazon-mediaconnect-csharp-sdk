using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record RouterInputDestinationEndpointConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router input that the destination endpoint represents.
    /// </summary>
    [JsonPropertyName("RouterInputArn")]
    public required string RouterInputArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
