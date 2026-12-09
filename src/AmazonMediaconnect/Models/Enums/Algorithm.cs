using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of algorithm that is used for the encryption (such as aes128, aes192, or aes256).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Algorithm>))]
public sealed class Algorithm : OpenStringEnum<Algorithm>
{
    private Algorithm(string value) : base(value)
    {
    }

    public static readonly Algorithm Aes128 = new("aes128");

    public static readonly Algorithm Aes192 = new("aes192");

    public static readonly Algorithm Aes256 = new("aes256");

    public TResult Match<TResult>(Func<TResult> onAes128,
        Func<TResult> onAes192,
        Func<TResult> onAes256,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aes128 => onAes128(),
            _ when this == Aes192 => onAes192(),
            _ when this == Aes256 => onAes256(),
            _ => otherwise(Value)
        };

    public void Match(Action onAes128, Action onAes192, Action onAes256, Action<string> otherwise)
    {
        if (this == Aes128) onAes128();
        else if (this == Aes192) onAes192();
        else if (this == Aes256) onAes256();
        else otherwise(Value);
    }
}
