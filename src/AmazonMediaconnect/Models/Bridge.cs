using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record Bridge
{
    /// <summary>
    /// The Amazon Resource Number (ARN) of the bridge.
    /// </summary>
    [JsonPropertyName("BridgeArn")]
    public required string BridgeArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Messages with details about the bridge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BridgeMessages")]
    public IReadOnlyList<MessageDetail>? BridgeMessages { get; init; }

    /// <summary>
    /// The state of the bridge.
    /// </summary>
    [JsonPropertyName("BridgeState")]
    public required BridgeState BridgeState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressGatewayBridge")]
    public EgressGatewayBridge? EgressGatewayBridge { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngressGatewayBridge")]
    public IngressGatewayBridge? IngressGatewayBridge { get; init; }

    /// <summary>
    /// The name of the bridge.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The outputs on this bridge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Outputs")]
    public IReadOnlyList<BridgeOutput>? Outputs { get; init; }

    /// <summary>
    /// The placement Amazon Resource Number (ARN) of the bridge.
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
    /// The sources on this bridge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sources")]
    public IReadOnlyList<BridgeSource>? Sources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Bridge? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BridgeArn.ValueEquals(other.BridgeArn)
            && BridgeMessages.ValueEquals(other.BridgeMessages)
            && BridgeState.ValueEquals(other.BridgeState)
            && EgressGatewayBridge.ValueEquals(other.EgressGatewayBridge)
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
        hash.AddValue(BridgeArn);
        hash.AddValue(BridgeMessages);
        hash.AddValue(BridgeState);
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
