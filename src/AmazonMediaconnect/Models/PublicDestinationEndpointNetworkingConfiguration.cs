using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record PublicDestinationEndpointNetworkingConfiguration
{
    /// <summary>
    /// The rules that specify which CIDR blocks can connect to the destination endpoint. You can specify up to 10 rules.
    /// </summary>
    [JsonPropertyName("DestinationAllowRules")]
    public required IReadOnlyList<PublicDestinationEndpointNetworkingConfigurationAllowRule> DestinationAllowRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PublicDestinationEndpointNetworkingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationAllowRules.ValueEquals(other.DestinationAllowRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationAllowRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
