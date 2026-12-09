using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record AddMediaStreamRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public MediaStreamAttributesRequest? Attributes { get; init; }

    /// <summary>
    /// The sample rate (in Hz) for the stream. If the media stream type is video or ancillary data, set this value to 90000. If the media stream type is audio, set this value to either 48000 or 96000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClockRate")]
    public int? ClockRate { get; init; }

    /// <summary>
    /// A description that can help you quickly identify what your media stream is used for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A unique identifier for the media stream.
    /// </summary>
    [JsonPropertyName("MediaStreamId")]
    public required int MediaStreamId { get; init; }

    /// <summary>
    /// A name that helps you distinguish one media stream from another.
    /// </summary>
    [JsonPropertyName("MediaStreamName")]
    public required string MediaStreamName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of media stream.
    /// </summary>
    [JsonPropertyName("MediaStreamType")]
    public required MediaStreamType MediaStreamType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resolution of the video.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoFormat")]
    public string? VideoFormat { get; init; }

    /// <summary>
    /// The key-value pairs that can be used to tag and organize the media stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaStreamTags")]
    public IReadOnlyDictionary<string, string>? MediaStreamTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddMediaStreamRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Attributes.ValueEquals(other.Attributes)
            && ClockRate.ValueEquals(other.ClockRate)
            && Description.ValueEquals(other.Description)
            && MediaStreamId.ValueEquals(other.MediaStreamId)
            && MediaStreamName.ValueEquals(other.MediaStreamName)
            && MediaStreamType.ValueEquals(other.MediaStreamType)
            && VideoFormat.ValueEquals(other.VideoFormat)
            && MediaStreamTags.ValueEquals(other.MediaStreamTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Attributes);
        hash.AddValue(ClockRate);
        hash.AddValue(Description);
        hash.AddValue(MediaStreamId);
        hash.AddValue(MediaStreamName);
        hash.AddValue(MediaStreamType);
        hash.AddValue(VideoFormat);
        hash.AddValue(MediaStreamTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
