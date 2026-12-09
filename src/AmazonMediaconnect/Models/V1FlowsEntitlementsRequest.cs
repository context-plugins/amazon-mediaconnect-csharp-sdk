using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record V1FlowsEntitlementsRequest
{
    /// <summary>
    /// The list of entitlements that you want to grant.
    /// </summary>
    [JsonPropertyName("Entitlements")]
    public required IReadOnlyList<GrantEntitlementRequest> Entitlements
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1FlowsEntitlementsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Entitlements.ValueEquals(other.Entitlements)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Entitlements);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
