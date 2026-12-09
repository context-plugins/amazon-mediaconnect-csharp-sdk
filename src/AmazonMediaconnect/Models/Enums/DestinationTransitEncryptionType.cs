using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of transit encryption applied to the destination content that this router output sends. Valid values include the following: SECRETS_MANAGER – The encryption key or passphrase is stored in Secrets Manager. AUTOMATIC – MediaConnect determines the encryption key when the endpoint connects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationTransitEncryptionType>))]
public sealed class DestinationTransitEncryptionType : OpenStringEnum<DestinationTransitEncryptionType>
{
    private DestinationTransitEncryptionType(string value) : base(value)
    {
    }

    public static readonly DestinationTransitEncryptionType SecretsManager = new("SECRETS_MANAGER");

    public static readonly DestinationTransitEncryptionType Automatic = new("AUTOMATIC");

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
