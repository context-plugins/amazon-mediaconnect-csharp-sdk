using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of transit decryption applied to the source content that this router input receives. Valid values include the following: SECRETS_MANAGER – The decryption key or passphrase is stored in Secrets Manager. AUTOMATIC – MediaConnect determines the decryption key when the endpoint connects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTransitDecryptionType>))]
public sealed class SourceTransitDecryptionType : OpenStringEnum<SourceTransitDecryptionType>
{
    private SourceTransitDecryptionType(string value) : base(value)
    {
    }

    public static readonly SourceTransitDecryptionType SecretsManager = new("SECRETS_MANAGER");

    public static readonly SourceTransitDecryptionType Automatic = new("AUTOMATIC");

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
