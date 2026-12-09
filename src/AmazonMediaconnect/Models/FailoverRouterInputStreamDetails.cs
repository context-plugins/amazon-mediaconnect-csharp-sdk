using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record FailoverRouterInputStreamDetails
{
    [JsonPropertyName("SourceIndexZeroStreamDetails")]
    public required FailoverRouterInputIndexedStreamDetails SourceIndexZeroStreamDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("SourceIndexOneStreamDetails")]
    public required FailoverRouterInputIndexedStreamDetails SourceIndexOneStreamDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
