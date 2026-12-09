using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record BridgeFlowOutput
{
    /// <summary>
    /// The Amazon Resource Number (ARN) of the cloud flow.
    /// </summary>
    [JsonPropertyName("FlowArn")]
    public required string FlowArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the flow source.
    /// </summary>
    [JsonPropertyName("FlowSourceArn")]
    public required string FlowSourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the bridge's output.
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
