using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record ListedBridge
{
    /// <summary>
    /// The ARN of the bridge.
    /// </summary>
    [JsonPropertyName("BridgeArn")]
    public required string BridgeArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state of the bridge.
    /// </summary>
    [JsonPropertyName("BridgeState")]
    public required BridgeState BridgeState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the bridge.
    /// </summary>
    [JsonPropertyName("BridgeType")]
    public required string BridgeType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the bridge.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the gateway associated with the bridge.
    /// </summary>
    [JsonPropertyName("PlacementArn")]
    public required string PlacementArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
