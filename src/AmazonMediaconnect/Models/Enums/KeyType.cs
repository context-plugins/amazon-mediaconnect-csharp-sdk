using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of key that is used for the encryption. If no keyType is provided, the service will use the default setting (static-key).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyType>))]
public sealed class KeyType : OpenStringEnum<KeyType>
{
    private KeyType(string value) : base(value)
    {
    }

    public static readonly KeyType Speke = new("speke");

    public static readonly KeyType StaticKey = new("static-key");

    public static readonly KeyType SrtPassword = new("srt-password");

    public TResult Match<TResult>(Func<TResult> onSpeke,
        Func<TResult> onStaticKey,
        Func<TResult> onSrtPassword,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Speke => onSpeke(),
            _ when this == StaticKey => onStaticKey(),
            _ when this == SrtPassword => onSrtPassword(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpeke, Action onStaticKey, Action onSrtPassword, Action<string> otherwise)
    {
        if (this == Speke) onSpeke();
        else if (this == StaticKey) onStaticKey();
        else if (this == SrtPassword) onSrtPassword();
        else otherwise(Value);
    }
}
