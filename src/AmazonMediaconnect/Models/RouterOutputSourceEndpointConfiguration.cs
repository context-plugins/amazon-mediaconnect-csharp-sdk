using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record RouterOutputSourceEndpointConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router output that the source endpoint represents.
    /// </summary>
    [JsonPropertyName("RouterOutputArn")]
    public required string RouterOutputArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
