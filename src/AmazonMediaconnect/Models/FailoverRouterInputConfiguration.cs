using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record FailoverRouterInputConfiguration
{
    /// <summary>
    /// The ARN of the network interface to use for this failover router input.
    /// </summary>
    [JsonPropertyName("NetworkInterfaceArn")]
    public required string NetworkInterfaceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of exactly two protocol configurations for the failover input sources. Both must use the same protocol type.
    /// </summary>
    [JsonPropertyName("ProtocolConfigurations")]
    public required IReadOnlyList<FailoverRouterInputProtocolConfiguration> ProtocolConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The mode for determining source priority in failover configurations.
    /// </summary>
    [JsonPropertyName("SourcePriorityMode")]
    public required SourcePriorityMode SourcePriorityMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The index (0 or 1) that specifies which source in the protocol configurations list is currently active. Used to control which of the two failover sources is currently selected. This field is ignored when sourcePriorityMode is set to NO_PRIORITY
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimarySourceIndex")]
    public int? PrimarySourceIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FailoverRouterInputConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInterfaceArn.ValueEquals(other.NetworkInterfaceArn)
            && ProtocolConfigurations.ValueEquals(other.ProtocolConfigurations)
            && SourcePriorityMode.ValueEquals(other.SourcePriorityMode)
            && PrimarySourceIndex.ValueEquals(other.PrimarySourceIndex)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInterfaceArn);
        hash.AddValue(ProtocolConfigurations);
        hash.AddValue(SourcePriorityMode);
        hash.AddValue(PrimarySourceIndex);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
