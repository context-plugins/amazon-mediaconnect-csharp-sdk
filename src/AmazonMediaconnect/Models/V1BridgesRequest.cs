using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record V1BridgesRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressGatewayBridge")]
    public AddEgressGatewayBridgeRequest? EgressGatewayBridge { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngressGatewayBridge")]
    public AddIngressGatewayBridgeRequest? IngressGatewayBridge { get; init; }

    /// <summary>
    /// The name of the bridge. This name can not be modified after the bridge is created.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The outputs that you want to add to this bridge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Outputs")]
    public IReadOnlyList<AddBridgeOutputRequest>? Outputs { get; init; }

    /// <summary>
    /// The bridge placement Amazon Resource Number (ARN).
    /// </summary>
    [JsonPropertyName("PlacementArn")]
    public required string PlacementArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceFailoverConfig")]
    public FailoverConfig? SourceFailoverConfig { get; init; }

    /// <summary>
    /// The sources that you want to add to this bridge.
    /// </summary>
    [JsonPropertyName("Sources")]
    public required IReadOnlyList<AddBridgeSourceRequest> Sources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1BridgesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EgressGatewayBridge.ValueEquals(other.EgressGatewayBridge)
            && IngressGatewayBridge.ValueEquals(other.IngressGatewayBridge)
            && Name.ValueEquals(other.Name)
            && Outputs.ValueEquals(other.Outputs)
            && PlacementArn.ValueEquals(other.PlacementArn)
            && SourceFailoverConfig.ValueEquals(other.SourceFailoverConfig)
            && Sources.ValueEquals(other.Sources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EgressGatewayBridge);
        hash.AddValue(IngressGatewayBridge);
        hash.AddValue(Name);
        hash.AddValue(Outputs);
        hash.AddValue(PlacementArn);
        hash.AddValue(SourceFailoverConfig);
        hash.AddValue(Sources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
