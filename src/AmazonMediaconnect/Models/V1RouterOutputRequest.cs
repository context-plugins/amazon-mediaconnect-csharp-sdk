using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record V1RouterOutputRequest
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
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("Configuration")]
    public required RouterOutputConfiguration Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum bitrate for the router output.
    /// </summary>
    [JsonPropertyName("MaximumBitrate")]
    public required int MaximumBitrate { get; init; }

    /// <summary>
    /// Specifies whether the router output can take inputs that are in different Regions. REGIONAL (default) - can only take inputs from same Region. GLOBAL - can take inputs from any Region.
    /// </summary>
    [JsonPropertyName("RoutingScope")]
    public required RoutingScopeV1RouterOutputRequest RoutingScope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tier level for the router output. The tier sets the maximum bitrate, in Mbps, for the router output. Valid values include the following: OUTPUT_20 – 20 Mbps OUTPUT_50 – 50 Mbps OUTPUT_100 – 100 Mbps OUTPUT_250 – 250 Mbps OUTPUT_500 – 500 Mbps The 250 Mbps and 500 Mbps tiers are high-bitrate tiers that support TR-07 (JPEG XS) workflows.
    /// </summary>
    [JsonPropertyName("Tier")]
    public required TierRouterOutput Tier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services Region for the router output. Defaults to the current region if not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionName")]
    public string? RegionName { get; init; }

    /// <summary>
    /// The Availability Zone where you want to create the router output. This must be a valid Availability Zone for the region specified by regionName, or the current region if no regionName is provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceConfiguration")]
    public MaintenanceConfiguration? MaintenanceConfiguration { get; init; }

    /// <summary>
    /// Key-value pairs that can be used to tag this router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FabricConfiguration")]
    public FabricConfiguration? FabricConfiguration { get; init; }

    /// <summary>
    /// A unique identifier for the request to ensure idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1RouterOutputRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Configuration.ValueEquals(other.Configuration)
            && MaximumBitrate.ValueEquals(other.MaximumBitrate)
            && RoutingScope.ValueEquals(other.RoutingScope)
            && Tier.ValueEquals(other.Tier)
            && RegionName.ValueEquals(other.RegionName)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && MaintenanceConfiguration.ValueEquals(other.MaintenanceConfiguration)
            && Tags.ValueEquals(other.Tags)
            && FabricConfiguration.ValueEquals(other.FabricConfiguration)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Configuration);
        hash.AddValue(MaximumBitrate);
        hash.AddValue(RoutingScope);
        hash.AddValue(Tier);
        hash.AddValue(RegionName);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(MaintenanceConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(FabricConfiguration);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
