using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of encryption key to use for MediaLive transit encryption.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionKeyTypeAwsMediaConnectOperationsApi>))]
public sealed class EncryptionKeyTypeAwsMediaConnectOperationsApi : OpenStringEnum<EncryptionKeyTypeAwsMediaConnectOperationsApi>
{
    private EncryptionKeyTypeAwsMediaConnectOperationsApi(string value) : base(value)
    {
    }

    public static readonly EncryptionKeyTypeAwsMediaConnectOperationsApi SecretsManager = new("SECRETS_MANAGER");

    public static readonly EncryptionKeyTypeAwsMediaConnectOperationsApi Automatic = new("AUTOMATIC");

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
