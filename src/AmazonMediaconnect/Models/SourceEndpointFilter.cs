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
public record SourceEndpointFilter
{
    /// <summary>
    /// Filters the results to source endpoints in the specified Amazon Web Services Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionNames")]
    public IReadOnlyList<string>? RegionNames { get; init; }

    /// <summary>
    /// Filters the results to source endpoints of the specified types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTypes")]
    public IReadOnlyList<SourceTypeSourceEndpointFilter>? SourceTypes { get; init; }

    /// <summary>
    /// Filters the results to source endpoints whose names contain the specified strings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NameContains")]
    public IReadOnlyList<string>? NameContains { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SourceEndpointFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegionNames.ValueEquals(other.RegionNames)
            && SourceTypes.ValueEquals(other.SourceTypes)
            && NameContains.ValueEquals(other.NameContains)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegionNames);
        hash.AddValue(SourceTypes);
        hash.AddValue(NameContains);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
