using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record V1RouterOutputTakeRouterInputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router input that you want to associate with a router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterInputArn")]
    public string? RouterInputArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
