using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record MergeRouterInputConfiguration
{
    /// <summary>
    /// The ARN of the network interface to use for this merge router input.
    /// </summary>
    [JsonPropertyName("NetworkInterfaceArn")]
    public required string NetworkInterfaceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of exactly two protocol configurations for the merge input sources. Both must use the same protocol type.
    /// </summary>
    [JsonPropertyName("ProtocolConfigurations")]
    public required IReadOnlyList<MergeRouterInputProtocolConfiguration> ProtocolConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time window in milliseconds for merging the two input sources.
    /// </summary>
    [JsonPropertyName("MergeRecoveryWindowMilliseconds")]
    public required int MergeRecoveryWindowMilliseconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MergeRouterInputConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInterfaceArn.ValueEquals(other.NetworkInterfaceArn)
            && ProtocolConfigurations.ValueEquals(other.ProtocolConfigurations)
            && MergeRecoveryWindowMilliseconds.ValueEquals(other.MergeRecoveryWindowMilliseconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInterfaceArn);
        hash.AddValue(ProtocolConfigurations);
        hash.AddValue(MergeRecoveryWindowMilliseconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
