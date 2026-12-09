using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record ListedRouterOutput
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
    /// The type of the router output.
    /// </summary>
    [JsonPropertyName("OutputType")]
    public required OutputType OutputType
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
    /// The current state of the association between the router output and its input.
    /// </summary>
    [JsonPropertyName("RoutedState")]
    public required RoutedState RoutedState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The AAmazon Web Services Region where the router output is located.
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
    /// The maximum bitrate of the router output.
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
    /// The number of messages associated with the router output.
    /// </summary>
    [JsonPropertyName("MessageCount")]
    public required int MessageCount { get; init; }

    /// <summary>
    /// The ARN of the router input associated with the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutedInputArn")]
    public string? RoutedInputArn { get; init; }

    /// <summary>
    /// The ARN of the network interface associated with the router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceArn")]
    public string? NetworkInterfaceArn { get; init; }

    /// <summary>
    /// The type of maintenance schedule currently associated with the listed router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceScheduleType")]
    public MaintenanceScheduleTypeListedRouterOutput? MaintenanceScheduleType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceSchedule")]
    public MaintenanceSchedule? MaintenanceSchedule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
