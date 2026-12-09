using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record BridgeFlowSource
{
    /// <summary>
    /// The ARN of the cloud flow used as a source of this bridge.
    /// </summary>
    [JsonPropertyName("FlowArn")]
    public required string FlowArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowVpcInterfaceAttachment")]
    public VpcInterfaceAttachment? FlowVpcInterfaceAttachment { get; init; }

    /// <summary>
    /// The name of the flow source.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputArn")]
    public string? OutputArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
