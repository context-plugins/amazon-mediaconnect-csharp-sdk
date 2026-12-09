using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The networking type of the destination endpoint. Valid values include the following: PUBLIC – The destination endpoint is publicly accessible. VPC – The destination endpoint is in a virtual private cloud (VPC).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationNetworkingType>))]
public sealed class DestinationNetworkingType : OpenStringEnum<DestinationNetworkingType>
{
    private DestinationNetworkingType(string value) : base(value)
    {
    }

    public static readonly DestinationNetworkingType Public = new("PUBLIC");

    public static readonly DestinationNetworkingType Vpc = new("VPC");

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
