using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record NdiConfig
{
    /// <summary>
    /// A setting that controls whether NDI® sources or outputs can be used in the flow. The default value is DISABLED. This value must be set as ENABLED for your flow to support NDI sources or outputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiState")]
    public NdiState? NdiState { get; init; }

    /// <summary>
    /// A prefix for the names of the NDI sources that the flow creates. If a custom name isn't specified, MediaConnect generates a unique 12-character ID as the prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MachineName")]
    public string? MachineName { get; init; }

    /// <summary>
    /// A list of up to three NDI discovery server configurations. While not required by the API, this configuration is necessary for NDI functionality to work properly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiDiscoveryServers")]
    public IReadOnlyList<NdiDiscoveryServerConfig>? NdiDiscoveryServers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NdiConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NdiState.ValueEquals(other.NdiState)
            && MachineName.ValueEquals(other.MachineName)
            && NdiDiscoveryServers.ValueEquals(other.NdiDiscoveryServers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NdiState);
        hash.AddValue(MachineName);
        hash.AddValue(NdiDiscoveryServers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
