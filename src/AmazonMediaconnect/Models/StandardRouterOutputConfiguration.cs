using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record StandardRouterOutputConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the network interface associated with the standard router output.
    /// </summary>
    [JsonPropertyName("NetworkInterfaceArn")]
    public required string NetworkInterfaceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("ProtocolConfiguration")]
    public required RouterOutputProtocolConfiguration ProtocolConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The protocol used by the standard router output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public ProtocolStandardRouterOutputConfiguration? Protocol { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
