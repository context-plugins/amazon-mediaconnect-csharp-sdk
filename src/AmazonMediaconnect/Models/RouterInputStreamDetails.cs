using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record RouterInputStreamDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationEndpoint")]
    public IReadOnlyDictionary<string, JsonElement>? DestinationEndpoint
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Standard")]
    public StandardRouterInputStreamDetails? Standard { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaLiveChannel")]
    public IReadOnlyDictionary<string, JsonElement>? MediaLiveChannel
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Failover")]
    public FailoverRouterInputStreamDetails? Failover { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaConnectFlow")]
    public IReadOnlyDictionary<string, JsonElement>? MediaConnectFlow
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Merge")]
    public MergeRouterInputStreamDetails? Merge { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouterInputStreamDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationEndpoint.ValueEquals(other.DestinationEndpoint)
            && Standard.ValueEquals(other.Standard)
            && MediaLiveChannel.ValueEquals(other.MediaLiveChannel)
            && Failover.ValueEquals(other.Failover)
            && MediaConnectFlow.ValueEquals(other.MediaConnectFlow)
            && Merge.ValueEquals(other.Merge)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationEndpoint);
        hash.AddValue(Standard);
        hash.AddValue(MediaLiveChannel);
        hash.AddValue(Failover);
        hash.AddValue(MediaConnectFlow);
        hash.AddValue(Merge);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
