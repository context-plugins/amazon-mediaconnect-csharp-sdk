using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Specifies the type of encryption key to use for transit encryption.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionKeyTypeRouterInputTransitEncryption>))]
public sealed class EncryptionKeyTypeRouterInputTransitEncryption : OpenStringEnum<EncryptionKeyTypeRouterInputTransitEncryption>
{
    private EncryptionKeyTypeRouterInputTransitEncryption(string value) : base(value)
    {
    }

    public static readonly EncryptionKeyTypeRouterInputTransitEncryption SecretsManager = new("SECRETS_MANAGER");

    public static readonly EncryptionKeyTypeRouterInputTransitEncryption Automatic = new("AUTOMATIC");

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
