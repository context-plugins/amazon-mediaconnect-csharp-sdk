using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record SourceEndpointRouterOutputConfiguration
{
    /// <summary>
    /// The entity that manages the lifecycle of the associated source endpoint. Valid values include the following: MANAGED – MediaConnect manages the lifecycle of the associated source endpoint. UNMANAGED – You manage the lifecycle of the associated source endpoint.
    /// </summary>
    [JsonPropertyName("EndpointLifecycleManagement")]
    public required EndpointLifecycleManagementSourceEndpointRouterOutputConfiguration EndpointLifecycleManagement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of transit encryption applied to the destination content that this router output sends. Valid values include the following: SECRETS_MANAGER – The encryption key or passphrase is stored in Secrets Manager. AUTOMATIC – MediaConnect determines the encryption key when the endpoint connects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationTransitEncryptionType")]
    public DestinationTransitEncryptionType? DestinationTransitEncryptionType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("DestinationTransitEncryption")]
    public required EndpointEncryptionConfiguration DestinationTransitEncryption
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
