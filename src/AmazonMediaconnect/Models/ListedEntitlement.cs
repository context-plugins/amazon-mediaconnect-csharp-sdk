using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record ListedEntitlement
{
    /// <summary>
    /// Percentage from 0-100 of the data transfer cost to be billed to the subscriber.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataTransferSubscriberFeePercent")]
    public int? DataTransferSubscriberFeePercent { get; init; }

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
    /// The name of the entitlement.
    /// </summary>
    [JsonPropertyName("EntitlementName")]
    public required string EntitlementName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
