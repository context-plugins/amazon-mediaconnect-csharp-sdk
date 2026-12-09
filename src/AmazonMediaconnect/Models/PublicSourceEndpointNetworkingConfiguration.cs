using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record PublicSourceEndpointNetworkingConfiguration
{
    /// <summary>
    /// The rules that specify which CIDR blocks can connect to the source endpoint. You can specify up to 10 rules.
    /// </summary>
    [JsonPropertyName("SourceAllowRules")]
    public required IReadOnlyList<PublicSourceEndpointNetworkingConfigurationAllowRule> SourceAllowRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PublicSourceEndpointNetworkingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceAllowRules.ValueEquals(other.SourceAllowRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceAllowRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
