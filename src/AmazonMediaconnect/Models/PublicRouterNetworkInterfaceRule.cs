using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record PublicRouterNetworkInterfaceRule
{
    /// <summary>
    /// The CIDR block that is allowed to access the public router network interface.
    /// </summary>
    [JsonPropertyName("Cidr")]
    public required string Cidr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
