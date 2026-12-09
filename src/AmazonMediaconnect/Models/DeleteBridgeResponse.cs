using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record DeleteBridgeResponse
{
    /// <summary>
    /// The ARN of the deleted bridge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BridgeArn")]
    public string? BridgeArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
