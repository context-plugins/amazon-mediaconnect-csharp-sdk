using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record VpcInterface
{
    /// <summary>
    /// Immutable and has to be a unique against other VpcInterfaces in this Flow.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// IDs of the network interfaces created in customer's account by MediaConnect.
    /// </summary>
    [JsonPropertyName("NetworkInterfaceIds")]
    public required IReadOnlyList<string> NetworkInterfaceIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of network interface.
    /// </summary>
    [JsonPropertyName("NetworkInterfaceType")]
    public required NetworkInterfaceType NetworkInterfaceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A role Arn MediaConnect can assume to create ENIs in your account.
    /// </summary>
    [JsonPropertyName("RoleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Security Group IDs to be used on ENI.
    /// </summary>
    [JsonPropertyName("SecurityGroupIds")]
    public required IReadOnlyList<string> SecurityGroupIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Subnet must be in the AZ of the Flow.
    /// </summary>
    [JsonPropertyName("SubnetId")]
    public required string SubnetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcInterface? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && NetworkInterfaceIds.ValueEquals(other.NetworkInterfaceIds)
            && NetworkInterfaceType.ValueEquals(other.NetworkInterfaceType)
            && RoleArn.ValueEquals(other.RoleArn)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && SubnetId.ValueEquals(other.SubnetId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(NetworkInterfaceIds);
        hash.AddValue(NetworkInterfaceType);
        hash.AddValue(RoleArn);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(SubnetId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
