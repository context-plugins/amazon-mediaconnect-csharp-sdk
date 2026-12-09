using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record V1FlowsEntitlementsRequestUpdateFlowEntitlement
{
    /// <summary>
    /// A description of the entitlement. This description appears only on the MediaConnect console and will not be seen by the subscriber or end user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encryption")]
    public UpdateEncryption? Encryption { get; init; }

    /// <summary>
    /// An indication of whether you want to enable the entitlement to allow access, or disable it to stop streaming content to the subscriber’s flow temporarily. If you don’t specify the entitlementStatus field in your request, MediaConnect leaves the value unchanged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntitlementStatus")]
    public EntitlementStatusV1FlowsEntitlementsRequest? EntitlementStatus { get; init; }

    /// <summary>
    /// The Amazon Web Services account IDs that you want to share your content with. The receiving accounts (subscribers) will be allowed to create their own flow using your content as the source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subscribers")]
    public IReadOnlyList<string>? Subscribers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1FlowsEntitlementsRequestUpdateFlowEntitlement? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && Encryption.ValueEquals(other.Encryption)
            && EntitlementStatus.ValueEquals(other.EntitlementStatus)
            && Subscribers.ValueEquals(other.Subscribers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(Encryption);
        hash.AddValue(EntitlementStatus);
        hash.AddValue(Subscribers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
