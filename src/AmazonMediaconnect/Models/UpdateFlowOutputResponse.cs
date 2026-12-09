using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record UpdateFlowOutputResponse
{
    /// <summary>
    /// The ARN of the flow that is associated with the updated output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowArn")]
    public string? FlowArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Output")]
    public Output? Output { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
