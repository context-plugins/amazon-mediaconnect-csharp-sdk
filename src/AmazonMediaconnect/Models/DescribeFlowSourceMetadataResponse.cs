using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record DescribeFlowSourceMetadataResponse
{
    /// <summary>
    /// The ARN of the flow that DescribeFlowSourceMetadata was performed on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowArn")]
    public string? FlowArn { get; init; }

    /// <summary>
    /// Provides a status code and message regarding issues found with the flow source metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Messages")]
    public IReadOnlyList<MessageDetail>? Messages { get; init; }

    /// <summary>
    /// The timestamp of the most recent change in metadata for this flow’s source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public string? Timestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransportMediaInfo")]
    public TransportMediaInfo? TransportMediaInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiInfo")]
    public NdiSourceMetadataInfo? NdiInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeFlowSourceMetadataResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlowArn.ValueEquals(other.FlowArn)
            && Messages.ValueEquals(other.Messages)
            && Timestamp.ValueEquals(other.Timestamp)
            && TransportMediaInfo.ValueEquals(other.TransportMediaInfo)
            && NdiInfo.ValueEquals(other.NdiInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlowArn);
        hash.AddValue(Messages);
        hash.AddValue(Timestamp);
        hash.AddValue(TransportMediaInfo);
        hash.AddValue(NdiInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
