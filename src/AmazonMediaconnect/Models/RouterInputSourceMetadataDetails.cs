using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record RouterInputSourceMetadataDetails
{
    /// <summary>
    /// Collection of metadata messages associated with the router input source.
    /// </summary>
    [JsonPropertyName("SourceMetadataMessages")]
    public required IReadOnlyList<RouterInputMessage> SourceMetadataMessages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the metadata was last updated.
    /// </summary>
    [JsonPropertyName("Timestamp")]
    public required string Timestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterInputMetadata")]
    public RouterInputMetadata? RouterInputMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouterInputSourceMetadataDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceMetadataMessages.ValueEquals(other.SourceMetadataMessages)
            && Timestamp.ValueEquals(other.Timestamp)
            && RouterInputMetadata.ValueEquals(other.RouterInputMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceMetadataMessages);
        hash.AddValue(Timestamp);
        hash.AddValue(RouterInputMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
