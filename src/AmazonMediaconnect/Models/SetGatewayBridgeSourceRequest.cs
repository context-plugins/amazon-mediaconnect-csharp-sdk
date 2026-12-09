using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record SetGatewayBridgeSourceRequest
{
    /// <summary>
    /// The ARN of the bridge feeding this flow.
    /// </summary>
    [JsonPropertyName("BridgeArn")]
    public required string BridgeArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcInterfaceAttachment")]
    public VpcInterfaceAttachment? VpcInterfaceAttachment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
