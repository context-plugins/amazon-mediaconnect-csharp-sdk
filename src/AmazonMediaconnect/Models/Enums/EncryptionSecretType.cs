using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of secret used to encrypt the connection. Valid values include the following: AES_128_KEY – A 128-bit AES encryption key. AES_192_KEY – A 192-bit AES encryption key. AES_256_KEY – A 256-bit AES encryption key. SRT_PASSPHRASE – An SRT passphrase.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionSecretType>))]
public sealed class EncryptionSecretType : OpenStringEnum<EncryptionSecretType>
{
    private EncryptionSecretType(string value) : base(value)
    {
    }

    public static readonly EncryptionSecretType Aes128Key = new("AES_128_KEY");

    public static readonly EncryptionSecretType Aes192Key = new("AES_192_KEY");

    public static readonly EncryptionSecretType Aes256Key = new("AES_256_KEY");

    public static readonly EncryptionSecretType SrtPassphrase = new("SRT_PASSPHRASE");

    public TResult Match<TResult>(Func<TResult> onAes128Key,
        Func<TResult> onAes192Key,
        Func<TResult> onAes256Key,
        Func<TResult> onSrtPassphrase,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aes128Key => onAes128Key(),
            _ when this == Aes192Key => onAes192Key(),
            _ when this == Aes256Key => onAes256Key(),
            _ when this == SrtPassphrase => onSrtPassphrase(),
            _ => otherwise(Value)
        };

    public void Match(Action onAes128Key,
        Action onAes192Key,
        Action onAes256Key,
        Action onSrtPassphrase,
        Action<string> otherwise)
    {
        if (this == Aes128Key) onAes128Key();
        else if (this == Aes192Key) onAes192Key();
        else if (this == Aes256Key) onAes256Key();
        else if (this == SrtPassphrase) onSrtPassphrase();
        else otherwise(Value);
    }
}
