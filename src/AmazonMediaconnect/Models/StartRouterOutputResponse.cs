using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record StartRouterOutputResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router output that was started.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the router output that was started.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current state of the router output after being started.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateStartRouterOutputResponse State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of maintenance schedule associated with the router output.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("MaintenanceScheduleType")]
    public string MaintenanceScheduleType { get; private init; } = "WINDOW";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("MaintenanceSchedule")]
    public required MaintenanceSchedule MaintenanceSchedule
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
