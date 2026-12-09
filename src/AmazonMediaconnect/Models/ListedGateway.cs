using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record ListedGateway
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway.
    /// </summary>
    [JsonPropertyName("GatewayArn")]
    public required string GatewayArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the gateway.
    /// </summary>
    [JsonPropertyName("GatewayState")]
    public required GatewayStateListedGateway GatewayState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the gateway.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
