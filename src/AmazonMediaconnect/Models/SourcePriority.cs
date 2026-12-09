using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record SourcePriority
{
    /// <summary>
    /// The name of the source you choose as the primary source for this flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimarySource")]
    public string? PrimarySource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
