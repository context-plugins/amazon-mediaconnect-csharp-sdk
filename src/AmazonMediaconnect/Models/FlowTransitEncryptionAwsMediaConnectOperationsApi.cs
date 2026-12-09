using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record FlowTransitEncryptionAwsMediaConnectOperationsApi
{
    /// <summary>
    /// The type of encryption key to use for flow transit encryption.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKeyType")]
    public EncryptionKeyTypeFlowTransitEncryption? EncryptionKeyType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("EncryptionKeyConfiguration")]
    public required FlowTransitEncryptionKeyConfiguration EncryptionKeyConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
