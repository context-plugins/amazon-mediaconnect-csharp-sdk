using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of encryption that the source uses for the connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceEncryptionType>))]
public sealed class SourceEncryptionType : OpenStringEnum<SourceEncryptionType>
{
    private SourceEncryptionType(string value) : base(value)
    {
    }

    public static readonly SourceEncryptionType SecretsManager = new("SECRETS_MANAGER");

    public static readonly SourceEncryptionType Automatic = new("AUTOMATIC");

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
