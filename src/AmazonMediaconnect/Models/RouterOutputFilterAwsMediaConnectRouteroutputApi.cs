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
public record RouterOutputFilterAwsMediaConnectRouteroutputApi
{
    /// <summary>
    /// The AWS Regions of the router outputs to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionNames")]
    public IReadOnlyList<string>? RegionNames { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the network interfaces associated with the router outputs to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceArns")]
    public IReadOnlyList<string>? NetworkInterfaceArns { get; init; }

    /// <summary>
    /// Filter criteria to list router outputs based on their routing scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingScopes")]
    public IReadOnlyList<RoutingScopeRouterOutputFilter>? RoutingScopes { get; init; }

    /// <summary>
    /// The types of router outputs to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputTypes")]
    public IReadOnlyList<OutputTypeRouterOutputFilter>? OutputTypes { get; init; }

    /// <summary>
    /// The ARNs of the router inputs associated with the router outputs to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutedInputArns")]
    public IReadOnlyList<string>? RoutedInputArns { get; init; }

    /// <summary>
    /// The names of the router outputs to include in the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NameContains")]
    public IReadOnlyList<string>? NameContains { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouterOutputFilterAwsMediaConnectRouteroutputApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegionNames.ValueEquals(other.RegionNames)
            && NetworkInterfaceArns.ValueEquals(other.NetworkInterfaceArns)
            && RoutingScopes.ValueEquals(other.RoutingScopes)
            && OutputTypes.ValueEquals(other.OutputTypes)
            && RoutedInputArns.ValueEquals(other.RoutedInputArns)
            && NameContains.ValueEquals(other.NameContains)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegionNames);
        hash.AddValue(NetworkInterfaceArns);
        hash.AddValue(RoutingScopes);
        hash.AddValue(OutputTypes);
        hash.AddValue(RoutedInputArns);
        hash.AddValue(NameContains);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
