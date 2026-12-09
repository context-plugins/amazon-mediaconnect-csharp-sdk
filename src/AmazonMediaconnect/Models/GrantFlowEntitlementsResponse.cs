using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record GrantFlowEntitlementsResponse
{
    /// <summary>
    /// The entitlements that were just granted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Entitlements")]
    public IReadOnlyList<Entitlement>? Entitlements { get; init; }

    /// <summary>
    /// The ARN of the flow that these entitlements were granted to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowArn")]
    public string? FlowArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GrantFlowEntitlementsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Entitlements.ValueEquals(other.Entitlements)
            && FlowArn.ValueEquals(other.FlowArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Entitlements);
        hash.AddValue(FlowArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
