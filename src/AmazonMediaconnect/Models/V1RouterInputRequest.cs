using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record V1RouterInputRequest
{
    /// <summary>
    /// The name of the router input.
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
    public required RouterInputConfiguration Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum bitrate for the router input.
    /// </summary>
    [JsonPropertyName("MaximumBitrate")]
    public required int MaximumBitrate { get; init; }

    /// <summary>
    /// Specifies whether the router input can be assigned to outputs in different Regions. REGIONAL (default) - connects only to outputs in same Region. GLOBAL - connects to outputs in any Region.
    /// </summary>
    [JsonPropertyName("RoutingScope")]
    public required RoutingScopeV1RouterInputRequest RoutingScope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tier level for the router input. The tier sets the maximum bitrate, in Mbps, for the router input. Valid values include the following: INPUT_20 – 20 Mbps INPUT_50 – 50 Mbps INPUT_100 – 100 Mbps INPUT_250 – 250 Mbps INPUT_500 – 500 Mbps The 250 Mbps and 500 Mbps tiers are high-bitrate tiers that support TR-07 (JPEG XS) workflows.
    /// </summary>
    [JsonPropertyName("Tier")]
    public required Tier Tier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services Region for the router input. Defaults to the current region if not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionName")]
    public string? RegionName { get; init; }

    /// <summary>
    /// The Availability Zone where you want to create the router input. This must be a valid Availability Zone for the region specified by regionName, or the current region if no regionName is provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryption")]
    public RouterInputTransitEncryption? TransitEncryption { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceConfiguration")]
    public MaintenanceConfiguration? MaintenanceConfiguration { get; init; }

    /// <summary>
    /// Key-value pairs that can be used to tag and organize this router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A unique identifier for the request to ensure idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentQualityAnalysisConfiguration")]
    public RouterContentQualityAnalysisConfiguration? ContentQualityAnalysisConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1RouterInputRequest? other)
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
            && TransitEncryption.ValueEquals(other.TransitEncryption)
            && MaintenanceConfiguration.ValueEquals(other.MaintenanceConfiguration)
            && Tags.ValueEquals(other.Tags)
            && ClientToken.ValueEquals(other.ClientToken)
            && ContentQualityAnalysisConfiguration.ValueEquals(other.ContentQualityAnalysisConfiguration)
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
        hash.AddValue(TransitEncryption);
        hash.AddValue(MaintenanceConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(ClientToken);
        hash.AddValue(ContentQualityAnalysisConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
