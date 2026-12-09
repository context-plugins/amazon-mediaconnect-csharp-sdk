using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record GrantEntitlementRequest
{
    /// <summary>
    /// Percentage from 0-100 of the data transfer cost to be billed to the subscriber.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataTransferSubscriberFeePercent")]
    public int? DataTransferSubscriberFeePercent { get; init; }

    /// <summary>
    /// A description of the entitlement. This description appears only on the MediaConnect console and will not be seen by the subscriber or end user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encryption")]
    public Encryption? Encryption { get; init; }

    /// <summary>
    /// An indication of whether the new entitlement should be enabled or disabled as soon as it is created. If you don’t specify the entitlementStatus field in your request, MediaConnect sets it to ENABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntitlementStatus")]
    public EntitlementStatusGrantEntitlementRequest? EntitlementStatus { get; init; }

    /// <summary>
    /// The name of the entitlement. This value must be unique within the current flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The Amazon Web Services account IDs that you want to share your content with. The receiving accounts (subscribers) will be allowed to create their own flows using your content as the source.
    /// </summary>
    [JsonPropertyName("Subscribers")]
    public required IReadOnlyList<string> Subscribers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The key-value pairs that can be used to tag and organize the entitlement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntitlementTags")]
    public IReadOnlyDictionary<string, string>? EntitlementTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GrantEntitlementRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataTransferSubscriberFeePercent.ValueEquals(other.DataTransferSubscriberFeePercent)
            && Description.ValueEquals(other.Description)
            && Encryption.ValueEquals(other.Encryption)
            && EntitlementStatus.ValueEquals(other.EntitlementStatus)
            && Name.ValueEquals(other.Name)
            && Subscribers.ValueEquals(other.Subscribers)
            && EntitlementTags.ValueEquals(other.EntitlementTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataTransferSubscriberFeePercent);
        hash.AddValue(Description);
        hash.AddValue(Encryption);
        hash.AddValue(EntitlementStatus);
        hash.AddValue(Name);
        hash.AddValue(Subscribers);
        hash.AddValue(EntitlementTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
