using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record RemoveFlowVpcInterfaceResponse
{
    /// <summary>
    /// The ARN of the flow that is associated with the VPC interface you removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowArn")]
    public string? FlowArn { get; init; }

    /// <summary>
    /// IDs of network interfaces associated with the removed VPC interface that MediaConnect was unable to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NonDeletedNetworkInterfaceIds")]
    public IReadOnlyList<string>? NonDeletedNetworkInterfaceIds { get; init; }

    /// <summary>
    /// The name of the VPC interface that was removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcInterfaceName")]
    public string? VpcInterfaceName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RemoveFlowVpcInterfaceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlowArn.ValueEquals(other.FlowArn)
            && NonDeletedNetworkInterfaceIds.ValueEquals(other.NonDeletedNetworkInterfaceIds)
            && VpcInterfaceName.ValueEquals(other.VpcInterfaceName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlowArn);
        hash.AddValue(NonDeletedNetworkInterfaceIds);
        hash.AddValue(VpcInterfaceName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
