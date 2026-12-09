using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record ThumbnailDetails
{
    /// <summary>
    /// The ARN of the flow that DescribeFlowSourceThumbnail was performed on.
    /// </summary>
    [JsonPropertyName("FlowArn")]
    public required string FlowArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Thumbnail Base64 string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Thumbnail")]
    public string? Thumbnail { get; init; }

    /// <summary>
    /// Status code and messages about the flow source thumbnail.
    /// </summary>
    [JsonPropertyName("ThumbnailMessages")]
    public required IReadOnlyList<MessageDetail> ThumbnailMessages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Timecode of thumbnail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timecode")]
    public string? Timecode { get; init; }

    /// <summary>
    /// The timestamp of when thumbnail was generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public string? Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThumbnailDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlowArn.ValueEquals(other.FlowArn)
            && Thumbnail.ValueEquals(other.Thumbnail)
            && ThumbnailMessages.ValueEquals(other.ThumbnailMessages)
            && Timecode.ValueEquals(other.Timecode)
            && Timestamp.ValueEquals(other.Timestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlowArn);
        hash.AddValue(Thumbnail);
        hash.AddValue(ThumbnailMessages);
        hash.AddValue(Timecode);
        hash.AddValue(Timestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
