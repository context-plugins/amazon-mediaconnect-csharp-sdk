using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record NdiSourceInfo
{
    /// <summary>
    /// The name of the upstream NDI sender.
    /// </summary>
    [JsonPropertyName("SourceName")]
    public required string SourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
