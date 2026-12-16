using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record RouterInput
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
    /// The Amazon Resource Name (ARN) of the router input.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the router input.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current state of the router input.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateAwsMediaConnectOperationsApi State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the router input.
    /// </summary>
    [JsonPropertyName("InputType")]
    public required InputType InputType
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
    /// The number of router outputs associated with the router input.
    /// </summary>
    [JsonPropertyName("RoutedOutputs")]
    public required int RoutedOutputs { get; init; }

    /// <summary>
    /// The maximum number of outputs that can be simultaneously routed to this input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumRoutedOutputs")]
    public int? MaximumRoutedOutputs { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the router input is located.
    /// </summary>
    [JsonPropertyName("RegionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Availability Zone of the router input.
    /// </summary>
    [JsonPropertyName("AvailabilityZone")]
    public required string AvailabilityZone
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
    /// The tier level for the router input. The tier sets the maximum bitrate, in Mbps, for the router input. Valid values include the following: INPUT_20 – 20 Mbps INPUT_50 – 50 Mbps INPUT_100 – 100 Mbps INPUT_250 – 250 Mbps INPUT_500 – 500 Mbps The 250 Mbps and 500 Mbps tiers are high-bitrate tiers that support TR-07 (JPEG XS) workflows.
    /// </summary>
    [JsonPropertyName("Tier")]
    public required Tier Tier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether the router input is configured for Regional or global routing.
    /// </summary>
    [JsonPropertyName("RoutingScope")]
    public required RoutingScope RoutingScope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the router input was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the router input was last updated.
    /// </summary>
    [JsonPropertyName("UpdatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The messages associated with the router input.
    /// </summary>
    [JsonPropertyName("Messages")]
    public required IReadOnlyList<RouterInputMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("TransitEncryption")]
    public required RouterInputTransitEncryption TransitEncryption
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Key-value pairs that can be used to tag and organize this router input.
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
    public required RouterInputStreamDetails StreamDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IP address of the router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// The type of maintenance configuration applied to this router input.
    /// </summary>
    [JsonPropertyName("MaintenanceType")]
    public required MaintenanceType MaintenanceType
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
    /// The type of maintenance schedule currently in effect for this router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceScheduleType")]
    public MaintenanceScheduleType? MaintenanceScheduleType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceSchedule")]
    public MaintenanceSchedule? MaintenanceSchedule { get; init; }

    /// <summary>
    /// The type of content quality analysis applied to the router input.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("ContentQualityAnalysisType")]
    public string ContentQualityAnalysisType { get; private init; } = "CONTENT_LEVEL";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("ContentQualityAnalysisConfiguration")]
    public required RouterContentQualityAnalysisConfiguration ContentQualityAnalysisConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of one or more destination endpoints that are associated with this router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedDestinationEndpointArns")]
    public IReadOnlyList<string>? AssociatedDestinationEndpointArns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouterInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && State.ValueEquals(other.State)
            && InputType.ValueEquals(other.InputType)
            && Configuration.ValueEquals(other.Configuration)
            && RoutedOutputs.ValueEquals(other.RoutedOutputs)
            && MaximumRoutedOutputs.ValueEquals(other.MaximumRoutedOutputs)
            && RegionName.ValueEquals(other.RegionName)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && MaximumBitrate.ValueEquals(other.MaximumBitrate)
            && Tier.ValueEquals(other.Tier)
            && RoutingScope.ValueEquals(other.RoutingScope)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Messages.ValueEquals(other.Messages)
            && TransitEncryption.ValueEquals(other.TransitEncryption)
            && Tags.ValueEquals(other.Tags)
            && StreamDetails.ValueEquals(other.StreamDetails)
            && IpAddress.ValueEquals(other.IpAddress)
            && MaintenanceType.ValueEquals(other.MaintenanceType)
            && MaintenanceConfiguration.ValueEquals(other.MaintenanceConfiguration)
            && MaintenanceScheduleType.ValueEquals(other.MaintenanceScheduleType)
            && MaintenanceSchedule.ValueEquals(other.MaintenanceSchedule)
            && ContentQualityAnalysisType.ValueEquals(other.ContentQualityAnalysisType)
            && ContentQualityAnalysisConfiguration.ValueEquals(other.ContentQualityAnalysisConfiguration)
            && AssociatedDestinationEndpointArns.ValueEquals(other.AssociatedDestinationEndpointArns)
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
        hash.AddValue(InputType);
        hash.AddValue(Configuration);
        hash.AddValue(RoutedOutputs);
        hash.AddValue(MaximumRoutedOutputs);
        hash.AddValue(RegionName);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(MaximumBitrate);
        hash.AddValue(Tier);
        hash.AddValue(RoutingScope);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Messages);
        hash.AddValue(TransitEncryption);
        hash.AddValue(Tags);
        hash.AddValue(StreamDetails);
        hash.AddValue(IpAddress);
        hash.AddValue(MaintenanceType);
        hash.AddValue(MaintenanceConfiguration);
        hash.AddValue(MaintenanceScheduleType);
        hash.AddValue(MaintenanceSchedule);
        hash.AddValue(ContentQualityAnalysisType);
        hash.AddValue(ContentQualityAnalysisConfiguration);
        hash.AddValue(AssociatedDestinationEndpointArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
