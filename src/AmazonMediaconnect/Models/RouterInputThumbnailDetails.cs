using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record RouterInputThumbnailDetails
{
    /// <summary>
    /// The messages associated with the router input thumbnail.
    /// </summary>
    [JsonPropertyName("ThumbnailMessages")]
    public required IReadOnlyList<RouterInputMessage> ThumbnailMessages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The thumbnail image, encoded as a Base64-encoded binary data object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Thumbnail")]
    public string? Thumbnail { get; init; }

    /// <summary>
    /// The timecode associated with the thumbnail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timecode")]
    public string? Timecode { get; init; }

    /// <summary>
    /// The timestamp associated with the thumbnail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public string? Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouterInputThumbnailDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThumbnailMessages.ValueEquals(other.ThumbnailMessages)
            && Thumbnail.ValueEquals(other.Thumbnail)
            && Timecode.ValueEquals(other.Timecode)
            && Timestamp.ValueEquals(other.Timestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThumbnailMessages);
        hash.AddValue(Thumbnail);
        hash.AddValue(Timecode);
        hash.AddValue(Timestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
