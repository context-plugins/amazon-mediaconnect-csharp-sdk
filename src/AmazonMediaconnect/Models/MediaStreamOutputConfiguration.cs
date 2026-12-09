using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record MediaStreamOutputConfiguration
{
    /// <summary>
    /// The transport parameters that are associated with each outbound media stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationConfigurations")]
    public IReadOnlyList<DestinationConfiguration>? DestinationConfigurations { get; init; }

    /// <summary>
    /// The format that was used to encode the data. For ancillary data streams, set the encoding name to smpte291. For audio streams, set the encoding name to pcm. For video, 2110 streams, set the encoding name to raw. For video, JPEG XS streams, set the encoding name to jxsv.
    /// </summary>
    [JsonPropertyName("EncodingName")]
    public required EncodingName EncodingName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncodingParameters")]
    public EncodingParameters? EncodingParameters { get; init; }

    /// <summary>
    /// The name of the media stream.
    /// </summary>
    [JsonPropertyName("MediaStreamName")]
    public required string MediaStreamName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MediaStreamOutputConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationConfigurations.ValueEquals(other.DestinationConfigurations)
            && EncodingName.ValueEquals(other.EncodingName)
            && EncodingParameters.ValueEquals(other.EncodingParameters)
            && MediaStreamName.ValueEquals(other.MediaStreamName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationConfigurations);
        hash.AddValue(EncodingName);
        hash.AddValue(EncodingParameters);
        hash.AddValue(MediaStreamName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
