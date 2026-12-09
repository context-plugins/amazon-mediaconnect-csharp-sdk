using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record AddBridgeFlowSourceRequest
{
    /// <summary>
    /// The Amazon Resource Number (ARN) of the flow to use as a source of this bridge.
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
    /// The name of the flow source. This name is used to reference the source and must be unique among sources in this bridge.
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
