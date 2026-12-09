using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record RouterNetworkInterfaceFilter
{
    /// <summary>
    /// The AWS Regions of the router network interfaces to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionNames")]
    public IReadOnlyList<string>? RegionNames { get; init; }

    /// <summary>
    /// The types of router network interfaces to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceTypes")]
    public IReadOnlyList<NetworkInterfaceTypeRouterNetworkInterfaceFilter>? NetworkInterfaceTypes { get; init; }

    /// <summary>
    /// The names of the router network interfaces to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NameContains")]
    public IReadOnlyList<string>? NameContains { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouterNetworkInterfaceFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegionNames.ValueEquals(other.RegionNames)
            && NetworkInterfaceTypes.ValueEquals(other.NetworkInterfaceTypes)
            && NameContains.ValueEquals(other.NameContains)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegionNames);
        hash.AddValue(NetworkInterfaceTypes);
        hash.AddValue(NameContains);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
