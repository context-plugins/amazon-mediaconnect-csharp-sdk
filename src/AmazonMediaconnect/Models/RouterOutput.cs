using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record RouterOutput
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
    /// The Amazon Resource Name (ARN) of the router output.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the router output.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The overall state of the router output.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateVariantBcoauj State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the router output.
    /// </summary>
    [JsonPropertyName("OutputType")]
    public required OutputType OutputType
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
    /// The current state of the association between the router output and its input.
    /// </summary>
    [JsonPropertyName("RoutedState")]
    public required RoutedState RoutedState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services Region where the router output is located.
    /// </summary>
    [JsonPropertyName("RegionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Availability Zone of the router output.
    /// </summary>
    [JsonPropertyName("AvailabilityZone")]
    public required string AvailabilityZone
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
    /// Indicates whether the router output is configured for Regional or global routing.
    /// </summary>
    [JsonPropertyName("RoutingScope")]
    public required RoutingScopeVariantOnvndg RoutingScope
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
    /// The timestamp when the router output was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the router output was last updated.
    /// </summary>
    [JsonPropertyName("UpdatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The messages associated with the router output.
    /// </summary>
    [JsonPropertyName("Messages")]
    public required IReadOnlyList<RouterOutputMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Key-value pairs that can be used to tag and organize this router output.
    /// </summary>
    [JsonPropertyName("Tags")]
    public required IReadOnlyDictionary<string, string> Tags
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("StreamDetails")]
    public required RouterOutputStreamDetails StreamDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IP address of the router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the router input associated with the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutedInputArn")]
    public string? RoutedInputArn { get; init; }

    /// <summary>
    /// The type of maintenance configuration applied to this router output.
    /// </summary>
    [JsonPropertyName("MaintenanceType")]
    public required MaintenanceTypeRouterOutput MaintenanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("MaintenanceConfiguration")]
    public required MaintenanceConfiguration MaintenanceConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of maintenance schedule currently in effect for this router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceScheduleType")]
    public MaintenanceScheduleTypeRouterOutput? MaintenanceScheduleType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceSchedule")]
    public MaintenanceSchedule? MaintenanceSchedule { get; init; }

    [JsonPropertyName("FabricConfiguration")]
    public required FabricConfiguration FabricConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of one or more source endpoints that are associated with this router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedSourceEndpointArns")]
    public IReadOnlyList<string>? AssociatedSourceEndpointArns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouterOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && State.ValueEquals(other.State)
            && OutputType.ValueEquals(other.OutputType)
            && Configuration.ValueEquals(other.Configuration)
            && RoutedState.ValueEquals(other.RoutedState)
            && RegionName.ValueEquals(other.RegionName)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && MaximumBitrate.ValueEquals(other.MaximumBitrate)
            && RoutingScope.ValueEquals(other.RoutingScope)
            && Tier.ValueEquals(other.Tier)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Messages.ValueEquals(other.Messages)
            && Tags.ValueEquals(other.Tags)
            && StreamDetails.ValueEquals(other.StreamDetails)
            && IpAddress.ValueEquals(other.IpAddress)
            && RoutedInputArn.ValueEquals(other.RoutedInputArn)
            && MaintenanceType.ValueEquals(other.MaintenanceType)
            && MaintenanceConfiguration.ValueEquals(other.MaintenanceConfiguration)
            && MaintenanceScheduleType.ValueEquals(other.MaintenanceScheduleType)
            && MaintenanceSchedule.ValueEquals(other.MaintenanceSchedule)
            && FabricConfiguration.ValueEquals(other.FabricConfiguration)
            && AssociatedSourceEndpointArns.ValueEquals(other.AssociatedSourceEndpointArns)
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
        hash.AddValue(OutputType);
        hash.AddValue(Configuration);
        hash.AddValue(RoutedState);
        hash.AddValue(RegionName);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(MaximumBitrate);
        hash.AddValue(RoutingScope);
        hash.AddValue(Tier);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Messages);
        hash.AddValue(Tags);
        hash.AddValue(StreamDetails);
        hash.AddValue(IpAddress);
        hash.AddValue(RoutedInputArn);
        hash.AddValue(MaintenanceType);
        hash.AddValue(MaintenanceConfiguration);
        hash.AddValue(MaintenanceScheduleType);
        hash.AddValue(MaintenanceSchedule);
        hash.AddValue(FabricConfiguration);
        hash.AddValue(AssociatedSourceEndpointArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
