using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of TLS encryption to use for the connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionType>))]
public sealed class EncryptionType : OpenStringEnum<EncryptionType>
{
    private EncryptionType(string value) : base(value)
    {
    }

    public static readonly EncryptionType Public = new("PUBLIC");

    public TResult Match<TResult>(Func<TResult> onPublic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else otherwise(Value);
    }
}
