using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record RouterOutputSourceEndpointAssociatedResourceDetails
{
    /// <summary>
    /// The name of the router output.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum bitrate of the router output, in bits per second.
    /// </summary>
    [JsonPropertyName("MaximumBitrate")]
    public required int MaximumBitrate { get; init; }

    /// <summary>
    /// The state of the router output.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateRouterOutputSourceEndpointAssociatedResourceDetails State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status messages for the router output.
    /// </summary>
    [JsonPropertyName("Messages")]
    public required IReadOnlyList<RouterOutputMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouterOutputSourceEndpointAssociatedResourceDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && MaximumBitrate.ValueEquals(other.MaximumBitrate)
            && State.ValueEquals(other.State)
            && Messages.ValueEquals(other.Messages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(MaximumBitrate);
        hash.AddValue(State);
        hash.AddValue(Messages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
