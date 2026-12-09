using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record MediaConnectFlowRouterOutputConfigurationAwsMediaConnectRouteroutputApi
{
    /// <summary>
    /// The ARN of the flow to connect to this router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowArn")]
    public string? FlowArn { get; init; }

    /// <summary>
    /// The ARN of the flow source to connect to this router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowSourceArn")]
    public string? FlowSourceArn { get; init; }

    [JsonPropertyName("DestinationTransitEncryption")]
    public required FlowTransitEncryption DestinationTransitEncryption
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
