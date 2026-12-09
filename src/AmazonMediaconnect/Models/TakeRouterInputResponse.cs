using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record TakeRouterInputResponse
{
    /// <summary>
    /// The state of the association between the router input and output.
    /// </summary>
    [JsonPropertyName("RoutedState")]
    public required RoutedStateTakeRouterInputResponse RoutedState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the associated router output.
    /// </summary>
    [JsonPropertyName("RouterOutputArn")]
    public required string RouterOutputArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the associated router output.
    /// </summary>
    [JsonPropertyName("RouterOutputName")]
    public required string RouterOutputName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the associated router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterInputArn")]
    public string? RouterInputArn { get; init; }

    /// <summary>
    /// The name of the associated router input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterInputName")]
    public string? RouterInputName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
