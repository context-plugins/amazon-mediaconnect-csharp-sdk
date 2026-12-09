using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record V1BridgesStateRequest
{
    /// <summary>
    /// The desired state for the bridge.
    /// </summary>
    [JsonPropertyName("DesiredState")]
    public required DesiredStateV1BridgesStateRequest DesiredState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
