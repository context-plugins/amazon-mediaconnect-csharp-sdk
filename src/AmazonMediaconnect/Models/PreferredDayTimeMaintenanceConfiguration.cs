using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record PreferredDayTimeMaintenanceConfiguration
{
    /// <summary>
    /// The preferred day for maintenance operations.
    /// </summary>
    [JsonPropertyName("Day")]
    public required Day Day
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The preferred time for maintenance operations.
    /// </summary>
    [JsonPropertyName("Time")]
    public required string Time
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
