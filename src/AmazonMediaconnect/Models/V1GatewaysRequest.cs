using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record V1GatewaysRequest
{
    /// <summary>
    /// The range of IP addresses that are allowed to contribute content or initiate output requests for flows communicating with this gateway. These IP addresses should be in the form of a Classless Inter-Domain Routing (CIDR) block; for example, 10.0.0.0/16.
    /// </summary>
    [JsonPropertyName("EgressCidrBlocks")]
    public required IReadOnlyList<string> EgressCidrBlocks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The list of networks that you want to add to the gateway.
    /// </summary>
    [JsonPropertyName("Networks")]
    public required IReadOnlyList<GatewayNetwork> Networks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1GatewaysRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EgressCidrBlocks.ValueEquals(other.EgressCidrBlocks)
            && Name.ValueEquals(other.Name)
            && Networks.ValueEquals(other.Networks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EgressCidrBlocks);
        hash.AddValue(Name);
        hash.AddValue(Networks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
