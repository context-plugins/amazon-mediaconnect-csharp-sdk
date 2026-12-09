using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of the router network interface.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkInterfaceTypePublic>))]
public sealed class NetworkInterfaceTypePublic : OpenStringEnum<NetworkInterfaceTypePublic>
{
    private NetworkInterfaceTypePublic(string value) : base(value)
    {
    }

    public static readonly NetworkInterfaceTypePublic Public = new("PUBLIC");

    public static readonly NetworkInterfaceTypePublic Vpc = new("VPC");

    public TResult Match<TResult>(Func<TResult> onPublic, Func<TResult> onVpc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Vpc => onVpc(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onVpc, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Vpc) onVpc();
        else otherwise(Value);
    }
}
