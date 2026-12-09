using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record MediaConnectFlowRouterInputConfiguration
{
    /// <summary>
    /// The ARN of the flow to connect to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowArn")]
    public string? FlowArn { get; init; }

    /// <summary>
    /// The ARN of the flow output to connect to this router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowOutputArn")]
    public string? FlowOutputArn { get; init; }

    [JsonPropertyName("SourceTransitDecryption")]
    public required FlowTransitEncryptionAwsMediaConnectOperationsApi SourceTransitDecryption
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
