using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record MediaStreamSourceConfiguration
{
    /// <summary>
    /// The format that was used to encode the data. For ancillary data streams, set the encoding name to smpte291. For audio streams, set the encoding name to pcm. For video, 2110 streams, set the encoding name to raw. For video, JPEG XS streams, set the encoding name to jxsv.
    /// </summary>
    [JsonPropertyName("EncodingName")]
    public required EncodingName EncodingName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The media streams that you want to associate with the source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputConfigurations")]
    public IReadOnlyList<InputConfiguration>? InputConfigurations { get; init; }

    /// <summary>
    /// A name that helps you distinguish one media stream from another.
    /// </summary>
    [JsonPropertyName("MediaStreamName")]
    public required string MediaStreamName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MediaStreamSourceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EncodingName.ValueEquals(other.EncodingName)
            && InputConfigurations.ValueEquals(other.InputConfigurations)
            && MediaStreamName.ValueEquals(other.MediaStreamName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EncodingName);
        hash.AddValue(InputConfigurations);
        hash.AddValue(MediaStreamName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
