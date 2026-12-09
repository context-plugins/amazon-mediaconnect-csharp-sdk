using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of encryption key to use for flow transit encryption.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionKeyTypeFlowTransitEncryption>))]
public sealed class EncryptionKeyTypeFlowTransitEncryption : OpenStringEnum<EncryptionKeyTypeFlowTransitEncryption>
{
    private EncryptionKeyTypeFlowTransitEncryption(string value) : base(value)
    {
    }

    public static readonly EncryptionKeyTypeFlowTransitEncryption SecretsManager = new("SECRETS_MANAGER");

    public static readonly EncryptionKeyTypeFlowTransitEncryption Automatic = new("AUTOMATIC");

    public TResult Match<TResult>(Func<TResult> onSecretsManager,
        Func<TResult> onAutomatic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SecretsManager => onSecretsManager(),
            _ when this == Automatic => onAutomatic(),
            _ => otherwise(Value)
        };

    public void Match(Action onSecretsManager, Action onAutomatic, Action<string> otherwise)
    {
        if (this == SecretsManager) onSecretsManager();
        else if (this == Automatic) onAutomatic();
        else otherwise(Value);
    }
}
