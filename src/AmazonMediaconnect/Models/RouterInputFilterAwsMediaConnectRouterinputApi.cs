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
public record RouterInputFilterAwsMediaConnectRouterinputApi
{
    /// <summary>
    /// The names of the router inputs to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NameContains")]
    public IReadOnlyList<string>? NameContains { get; init; }

    /// <summary>
    /// The AWS Regions of the router inputs to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionNames")]
    public IReadOnlyList<string>? RegionNames { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the network interfaces associated with the router inputs to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceArns")]
    public IReadOnlyList<string>? NetworkInterfaceArns { get; init; }

    /// <summary>
    /// Filter criteria to list router inputs based on their routing scope (REGIONAL or GLOBAL).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingScopes")]
    public IReadOnlyList<RoutingScopeRouterInputFilter>? RoutingScopes { get; init; }

    /// <summary>
    /// The types of router inputs to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputTypes")]
    public IReadOnlyList<InputTypeRouterInputFilter>? InputTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouterInputFilterAwsMediaConnectRouterinputApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NameContains.ValueEquals(other.NameContains)
            && RegionNames.ValueEquals(other.RegionNames)
            && NetworkInterfaceArns.ValueEquals(other.NetworkInterfaceArns)
            && RoutingScopes.ValueEquals(other.RoutingScopes)
            && InputTypes.ValueEquals(other.InputTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NameContains);
        hash.AddValue(RegionNames);
        hash.AddValue(NetworkInterfaceArns);
        hash.AddValue(RoutingScopes);
        hash.AddValue(InputTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
