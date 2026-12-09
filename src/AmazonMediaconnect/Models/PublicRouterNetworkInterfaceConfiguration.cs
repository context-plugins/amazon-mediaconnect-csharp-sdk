using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record PublicRouterNetworkInterfaceConfiguration
{
    /// <summary>
    /// The list of allowed CIDR blocks for the public router network interface.
    /// </summary>
    [JsonPropertyName("AllowRules")]
    public required IReadOnlyList<PublicRouterNetworkInterfaceRule> AllowRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PublicRouterNetworkInterfaceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowRules.ValueEquals(other.AllowRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
