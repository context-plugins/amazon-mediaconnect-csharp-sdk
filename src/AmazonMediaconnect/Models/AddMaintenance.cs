using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record AddMaintenance
{
    /// <summary>
    /// A day of a week when the maintenance will happen.
    /// </summary>
    [JsonPropertyName("MaintenanceDay")]
    public required MaintenanceDay MaintenanceDay
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// UTC time when the maintenance will happen. Use 24-hour HH:MM format. Minutes must be 00. Example: 13:00. The default value is 02:00.
    /// </summary>
    [JsonPropertyName("MaintenanceStartHour")]
    public required string MaintenanceStartHour
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
