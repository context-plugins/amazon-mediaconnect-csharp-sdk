using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of network interface.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkInterfaceType>))]
public sealed class NetworkInterfaceType : OpenStringEnum<NetworkInterfaceType>
{
    private NetworkInterfaceType(string value) : base(value)
    {
    }

    public static readonly NetworkInterfaceType Ena = new("ena");

    public static readonly NetworkInterfaceType Efa = new("efa");

    public TResult Match<TResult>(Func<TResult> onEna, Func<TResult> onEfa, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ena => onEna(),
            _ when this == Efa => onEfa(),
            _ => otherwise(Value)
        };

    public void Match(Action onEna, Action onEfa, Action<string> otherwise)
    {
        if (this == Ena) onEna();
        else if (this == Efa) onEfa();
        else otherwise(Value);
    }
}
