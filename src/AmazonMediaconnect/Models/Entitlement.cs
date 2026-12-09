using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record Entitlement
{
    /// <summary>
    /// Percentage from 0-100 of the data transfer cost to be billed to the subscriber.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataTransferSubscriberFeePercent")]
    public int? DataTransferSubscriberFeePercent { get; init; }

    /// <summary>
    /// A description of the entitlement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encryption")]
    public Encryption? Encryption { get; init; }

    /// <summary>
    /// The ARN of the entitlement.
    /// </summary>
    [JsonPropertyName("EntitlementArn")]
    public required string EntitlementArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An indication of whether the entitlement is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntitlementStatus")]
    public EntitlementStatus? EntitlementStatus { get; init; }

    /// <summary>
    /// The name of the entitlement.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account IDs that you want to share your content with. The receiving accounts (subscribers) will be allowed to create their own flow using your content as the source.
    /// </summary>
    [JsonPropertyName("Subscribers")]
    public required IReadOnlyList<string> Subscribers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Entitlement? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataTransferSubscriberFeePercent.ValueEquals(other.DataTransferSubscriberFeePercent)
            && Description.ValueEquals(other.Description)
            && Encryption.ValueEquals(other.Encryption)
            && EntitlementArn.ValueEquals(other.EntitlementArn)
            && EntitlementStatus.ValueEquals(other.EntitlementStatus)
            && Name.ValueEquals(other.Name)
            && Subscribers.ValueEquals(other.Subscribers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataTransferSubscriberFeePercent);
        hash.AddValue(Description);
        hash.AddValue(Encryption);
        hash.AddValue(EntitlementArn);
        hash.AddValue(EntitlementStatus);
        hash.AddValue(Name);
        hash.AddValue(Subscribers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
