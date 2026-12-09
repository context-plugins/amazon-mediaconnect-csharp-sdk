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
public record RouterOutputStreamDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Standard")]
    public StandardRouterOutputStreamDetails? Standard { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaConnectFlow")]
    public IReadOnlyDictionary<string, JsonElement>? MediaConnectFlow
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaLiveInput")]
    public IReadOnlyDictionary<string, JsonElement>? MediaLiveInput
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceEndpoint")]
    public IReadOnlyDictionary<string, JsonElement>? SourceEndpoint
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouterOutputStreamDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Standard.ValueEquals(other.Standard)
            && MediaConnectFlow.ValueEquals(other.MediaConnectFlow)
            && MediaLiveInput.ValueEquals(other.MediaLiveInput)
            && SourceEndpoint.ValueEquals(other.SourceEndpoint)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Standard);
        hash.AddValue(MediaConnectFlow);
        hash.AddValue(MediaLiveInput);
        hash.AddValue(SourceEndpoint);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
