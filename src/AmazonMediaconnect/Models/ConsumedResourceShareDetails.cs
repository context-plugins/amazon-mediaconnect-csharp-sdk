using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record ConsumedResourceShareDetails
{
    /// <summary>
    /// The ID of the Amazon Web Services account that owns the shared endpoint.
    /// </summary>
    [JsonPropertyName("OwnerAccountId")]
    public required string OwnerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
