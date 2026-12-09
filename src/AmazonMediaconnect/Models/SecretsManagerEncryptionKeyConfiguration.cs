using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record SecretsManagerEncryptionKeyConfiguration
{
    /// <summary>
    /// The ARN of the Secrets Manager secret used for transit encryption.
    /// </summary>
    [JsonPropertyName("SecretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the IAM role assumed by MediaConnect to access the Secrets Manager secret.
    /// </summary>
    [JsonPropertyName("RoleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
