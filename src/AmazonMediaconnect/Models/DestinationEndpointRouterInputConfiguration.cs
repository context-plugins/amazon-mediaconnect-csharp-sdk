using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record DestinationEndpointRouterInputConfiguration
{
    /// <summary>
    /// The entity that manages the lifecycle of the associated destination endpoint. Valid values include the following: MANAGED – MediaConnect manages the lifecycle of the associated destination endpoint. UNMANAGED – You manage the lifecycle of the associated destination endpoint.
    /// </summary>
    [JsonPropertyName("EndpointLifecycleManagement")]
    public required EndpointLifecycleManagement EndpointLifecycleManagement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of transit decryption applied to the source content that this router input receives. Valid values include the following: SECRETS_MANAGER – The decryption key or passphrase is stored in Secrets Manager. AUTOMATIC – MediaConnect determines the decryption key when the endpoint connects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTransitDecryptionType")]
    public SourceTransitDecryptionType? SourceTransitDecryptionType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("SourceTransitDecryption")]
    public required EndpointEncryptionConfiguration SourceTransitDecryption
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
