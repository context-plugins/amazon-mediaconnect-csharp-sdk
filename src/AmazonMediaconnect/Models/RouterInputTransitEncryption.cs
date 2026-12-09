using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record RouterInputTransitEncryption
{
    /// <summary>
    /// Specifies the type of encryption key to use for transit encryption.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKeyType")]
    public EncryptionKeyTypeRouterInputTransitEncryption? EncryptionKeyType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("EncryptionKeyConfiguration")]
    public required RouterInputTransitEncryptionKeyConfiguration EncryptionKeyConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
