using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record CreateRouterNetworkInterfaceResponse
{
    [JsonPropertyName("RouterNetworkInterface")]
    public required RouterNetworkInterface RouterNetworkInterface
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
