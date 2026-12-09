using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record WindowMaintenanceSchedule
{
    /// <summary>
    /// The start time of the maintenance window.
    /// </summary>
    [JsonPropertyName("Start")]
    public required string Start
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The end time of the maintenance window.
    /// </summary>
    [JsonPropertyName("End")]
    public required string End
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the maintenance window is scheduled to occur.
    /// </summary>
    [JsonPropertyName("ScheduledTime")]
    public required string ScheduledTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
