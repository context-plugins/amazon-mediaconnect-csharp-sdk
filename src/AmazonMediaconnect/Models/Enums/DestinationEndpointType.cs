using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of the connected destination endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationEndpointType>))]
public sealed class DestinationEndpointType : OpenStringEnum<DestinationEndpointType>
{
    private DestinationEndpointType(string value) : base(value)
    {
    }

    public static readonly DestinationEndpointType Standard = new("STANDARD");

    public static readonly DestinationEndpointType RouterInput = new("ROUTER_INPUT");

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
