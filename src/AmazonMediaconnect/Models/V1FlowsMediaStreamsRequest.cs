using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record V1FlowsMediaStreamsRequest
{
    /// <summary>
    /// The media streams that you want to add to the flow.
    /// </summary>
    [JsonPropertyName("MediaStreams")]
    public required IReadOnlyList<AddMediaStreamRequest> MediaStreams
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1FlowsMediaStreamsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MediaStreams.ValueEquals(other.MediaStreams)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MediaStreams);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
