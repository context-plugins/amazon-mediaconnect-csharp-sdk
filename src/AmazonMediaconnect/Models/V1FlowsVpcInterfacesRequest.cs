using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record V1FlowsVpcInterfacesRequest
{
    /// <summary>
    /// A list of VPC interfaces that you want to add to the flow.
    /// </summary>
    [JsonPropertyName("VpcInterfaces")]
    public required IReadOnlyList<VpcInterfaceRequest> VpcInterfaces
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1FlowsVpcInterfacesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcInterfaces.ValueEquals(other.VpcInterfaces)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcInterfaces);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
