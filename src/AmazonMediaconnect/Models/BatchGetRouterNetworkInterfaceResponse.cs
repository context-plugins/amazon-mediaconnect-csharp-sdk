using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record BatchGetRouterNetworkInterfaceResponse
{
    /// <summary>
    /// An array of router network interfaces that were successfully retrieved.
    /// </summary>
    [JsonPropertyName("RouterNetworkInterfaces")]
    public required IReadOnlyList<RouterNetworkInterface> RouterNetworkInterfaces
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of errors that occurred when retrieving the requested router network interfaces.
    /// </summary>
    [JsonPropertyName("Errors")]
    public required IReadOnlyList<BatchGetRouterNetworkInterfaceError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetRouterNetworkInterfaceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RouterNetworkInterfaces.ValueEquals(other.RouterNetworkInterfaces)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RouterNetworkInterfaces);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
