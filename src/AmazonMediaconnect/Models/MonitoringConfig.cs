using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record MonitoringConfig
{
    /// <summary>
    /// Indicates whether thumbnails are enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThumbnailState")]
    public ThumbnailState? ThumbnailState { get; init; }

    /// <summary>
    /// Contains the settings for audio stream metrics monitoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioMonitoringSettings")]
    public IReadOnlyList<AudioMonitoringSetting>? AudioMonitoringSettings { get; init; }

    /// <summary>
    /// Indicates whether content quality analysis is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentQualityAnalysisState")]
    public ContentQualityAnalysisState? ContentQualityAnalysisState { get; init; }

    /// <summary>
    /// Contains the settings for video stream metrics monitoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoMonitoringSettings")]
    public IReadOnlyList<VideoMonitoringSetting>? VideoMonitoringSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MonitoringConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThumbnailState.ValueEquals(other.ThumbnailState)
            && AudioMonitoringSettings.ValueEquals(other.AudioMonitoringSettings)
            && ContentQualityAnalysisState.ValueEquals(other.ContentQualityAnalysisState)
            && VideoMonitoringSettings.ValueEquals(other.VideoMonitoringSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThumbnailState);
        hash.AddValue(AudioMonitoringSettings);
        hash.AddValue(ContentQualityAnalysisState);
        hash.AddValue(VideoMonitoringSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
