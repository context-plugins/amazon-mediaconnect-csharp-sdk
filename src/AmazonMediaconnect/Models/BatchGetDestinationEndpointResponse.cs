using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record BatchGetDestinationEndpointResponse
{
    /// <summary>
    /// The destination endpoints that MediaConnect successfully retrieved.
    /// </summary>
    [JsonPropertyName("DestinationEndpoints")]
    public required IReadOnlyList<DestinationEndpoint> DestinationEndpoints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The errors for any destination endpoints that MediaConnect couldn't retrieve.
    /// </summary>
    [JsonPropertyName("Errors")]
    public required IReadOnlyList<BatchGetDestinationEndpointError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetDestinationEndpointResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationEndpoints.ValueEquals(other.DestinationEndpoints)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationEndpoints);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
