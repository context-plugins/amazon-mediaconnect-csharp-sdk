using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record MulticastSourceSettings
{
    /// <summary>
    /// The IP address of the source for source-specific multicast (SSM).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MulticastSourceIp")]
    public string? MulticastSourceIp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
