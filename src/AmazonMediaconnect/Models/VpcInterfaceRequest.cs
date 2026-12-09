using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record VpcInterfaceRequest
{
    /// <summary>
    /// The name for the VPC interface. This name must be unique within the flow.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceType")]
    public NetworkInterfaceType? NetworkInterfaceType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the role that you created when you set up MediaConnect as a trusted service.
    /// </summary>
    [JsonPropertyName("RoleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A virtual firewall to control inbound and outbound traffic.
    /// </summary>
    [JsonPropertyName("SecurityGroupIds")]
    public required IReadOnlyList<string> SecurityGroupIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subnet IDs that you want to use for your VPC interface. A range of IP addresses in your VPC. When you create your VPC, you specify a range of IPv4 addresses for the VPC in the form of a Classless Inter-Domain Routing (CIDR) block; for example, 10.0.0.0/16. This is the primary CIDR block for your VPC. When you create a subnet for your VPC, you specify the CIDR block for the subnet, which is a subset of the VPC CIDR block. The subnets that you use across all VPC interfaces on the flow must be in the same Availability Zone as the flow.
    /// </summary>
    [JsonPropertyName("SubnetId")]
    public required string SubnetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The key-value pairs that can be used to tag and organize the VPC network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcInterfaceTags")]
    public IReadOnlyDictionary<string, string>? VpcInterfaceTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcInterfaceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && NetworkInterfaceType.ValueEquals(other.NetworkInterfaceType)
            && RoleArn.ValueEquals(other.RoleArn)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && SubnetId.ValueEquals(other.SubnetId)
            && VpcInterfaceTags.ValueEquals(other.VpcInterfaceTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(NetworkInterfaceType);
        hash.AddValue(RoleArn);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(SubnetId);
        hash.AddValue(VpcInterfaceTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
