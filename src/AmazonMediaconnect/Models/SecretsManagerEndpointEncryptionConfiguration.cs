using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record SecretsManagerEndpointEncryptionConfiguration
{
    /// <summary>
    /// The type of secret used to encrypt the connection. Valid values include the following: AES_128_KEY – A 128-bit AES encryption key. AES_192_KEY – A 192-bit AES encryption key. AES_256_KEY – A 256-bit AES encryption key. SRT_PASSPHRASE – An SRT passphrase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionSecretType")]
    public EncryptionSecretType? EncryptionSecretType { get; init; }

    [JsonPropertyName("EncryptionSecret")]
    public required EndpointEncryptionSecretConfiguration EncryptionSecret
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
