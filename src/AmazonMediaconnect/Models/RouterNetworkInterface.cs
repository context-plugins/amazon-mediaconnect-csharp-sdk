using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record RouterNetworkInterface
{
    /// <summary>
    /// The name of the router network interface.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the router network interface.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the router network interface.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current state of the router network interface.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateWithoutStandby State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the router network interface.
    /// </summary>
    [JsonPropertyName("NetworkInterfaceType")]
    public required NetworkInterfaceTypePublic NetworkInterfaceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("Configuration")]
    public required RouterNetworkInterfaceConfiguration Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of router outputs associated with the network interface.
    /// </summary>
    [JsonPropertyName("AssociatedOutputCount")]
    public required int AssociatedOutputCount { get; init; }

    /// <summary>
    /// The number of router inputs associated with the network interface.
    /// </summary>
    [JsonPropertyName("AssociatedInputCount")]
    public required int AssociatedInputCount { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the router network interface is located.
    /// </summary>
    [JsonPropertyName("RegionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the router network interface was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the router network interface was last updated.
    /// </summary>
    [JsonPropertyName("UpdatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Key-value pairs that can be used to tag and organize this router network interface.
    /// </summary>
    [JsonPropertyName("Tags")]
    public required IReadOnlyDictionary<string, string> Tags
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouterNetworkInterface? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && State.ValueEquals(other.State)
            && NetworkInterfaceType.ValueEquals(other.NetworkInterfaceType)
            && Configuration.ValueEquals(other.Configuration)
            && AssociatedOutputCount.ValueEquals(other.AssociatedOutputCount)
            && AssociatedInputCount.ValueEquals(other.AssociatedInputCount)
            && RegionName.ValueEquals(other.RegionName)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(State);
        hash.AddValue(NetworkInterfaceType);
        hash.AddValue(Configuration);
        hash.AddValue(AssociatedOutputCount);
        hash.AddValue(AssociatedInputCount);
        hash.AddValue(RegionName);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
