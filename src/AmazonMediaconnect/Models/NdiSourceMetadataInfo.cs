using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record NdiSourceMetadataInfo
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveSource")]
    public NdiSourceInfo? ActiveSource { get; init; }

    /// <summary>
    /// A list of the available upstream NDI senders aggregated from all of your configured discovery servers.
    /// </summary>
    [JsonPropertyName("DiscoveredSources")]
    public required IReadOnlyList<NdiSourceInfo> DiscoveredSources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("MediaInfo")]
    public required NdiMediaInfo MediaInfo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Any status messages or error codes related to the NDI source and its metadata.
    /// </summary>
    [JsonPropertyName("Messages")]
    public required IReadOnlyList<MessageDetail> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NdiSourceMetadataInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActiveSource.ValueEquals(other.ActiveSource)
            && DiscoveredSources.ValueEquals(other.DiscoveredSources)
            && MediaInfo.ValueEquals(other.MediaInfo)
            && Messages.ValueEquals(other.Messages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActiveSource);
        hash.AddValue(DiscoveredSources);
        hash.AddValue(MediaInfo);
        hash.AddValue(Messages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
