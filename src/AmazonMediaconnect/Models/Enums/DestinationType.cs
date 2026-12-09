using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of the destination endpoint. Valid values include the following: STANDARD – A destination endpoint that represents an external destination over a standard protocol, such as RTP, RIST, or SRT. ROUTER_INPUT – A destination endpoint that represents a router input.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationType>))]
public sealed class DestinationType : OpenStringEnum<DestinationType>
{
    private DestinationType(string value) : base(value)
    {
    }

    public static readonly DestinationType Standard = new("STANDARD");

    public static readonly DestinationType RouterInput = new("ROUTER_INPUT");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onRouterInput,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == RouterInput => onRouterInput(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onRouterInput, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == RouterInput) onRouterInput();
        else otherwise(Value);
    }
}
