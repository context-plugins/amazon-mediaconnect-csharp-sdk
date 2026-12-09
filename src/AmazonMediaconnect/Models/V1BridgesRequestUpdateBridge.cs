using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record V1BridgesRequestUpdateBridge
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressGatewayBridge")]
    public UpdateEgressGatewayBridgeRequest? EgressGatewayBridge { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngressGatewayBridge")]
    public UpdateIngressGatewayBridgeRequest? IngressGatewayBridge { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceFailoverConfig")]
    public UpdateFailoverConfig? SourceFailoverConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
