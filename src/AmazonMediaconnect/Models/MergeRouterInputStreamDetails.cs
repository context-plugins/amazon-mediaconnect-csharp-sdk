using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record MergeRouterInputStreamDetails
{
    [JsonPropertyName("SourceIndexZeroStreamDetails")]
    public required MergeRouterInputIndexedStreamDetails SourceIndexZeroStreamDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("SourceIndexOneStreamDetails")]
    public required MergeRouterInputIndexedStreamDetails SourceIndexOneStreamDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
