using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record TransportMediaInfo
{
    /// <summary>
    /// The list of transport stream programs in the current flow's source.
    /// </summary>
    [JsonPropertyName("Programs")]
    public required IReadOnlyList<TransportStreamProgram> Programs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The transport stream ID (TSID) of the source, from the Program Association Table (PAT).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TsId")]
    public int? TsId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransportMediaInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Programs.ValueEquals(other.Programs)
            && TsId.ValueEquals(other.TsId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Programs);
        hash.AddValue(TsId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
