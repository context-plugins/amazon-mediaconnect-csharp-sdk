using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record Gateway
{
    /// <summary>
    /// The range of IP addresses that contribute content or initiate output requests for flows communicating with this gateway. These IP addresses should be in the form of a Classless Inter-Domain Routing (CIDR) block; for example, 10.0.0.0/16.
    /// </summary>
    [JsonPropertyName("EgressCidrBlocks")]
    public required IReadOnlyList<string> EgressCidrBlocks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway.
    /// </summary>
    [JsonPropertyName("GatewayArn")]
    public required string GatewayArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Messages with information about the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayMessages")]
    public IReadOnlyList<MessageDetail>? GatewayMessages { get; init; }

    /// <summary>
    /// The current status of the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayState")]
    public GatewayState? GatewayState { get; init; }

    /// <summary>
    /// The name of the gateway. This name can not be modified after the gateway is created.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of networks in the gateway.
    /// </summary>
    [JsonPropertyName("Networks")]
    public required IReadOnlyList<GatewayNetwork> Networks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Gateway? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EgressCidrBlocks.ValueEquals(other.EgressCidrBlocks)
            && GatewayArn.ValueEquals(other.GatewayArn)
            && GatewayMessages.ValueEquals(other.GatewayMessages)
            && GatewayState.ValueEquals(other.GatewayState)
            && Name.ValueEquals(other.Name)
            && Networks.ValueEquals(other.Networks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EgressCidrBlocks);
        hash.AddValue(GatewayArn);
        hash.AddValue(GatewayMessages);
        hash.AddValue(GatewayState);
        hash.AddValue(Name);
        hash.AddValue(Networks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
