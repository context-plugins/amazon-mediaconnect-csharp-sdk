using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DestinationTypeDestinationEndpointFilter>))]
public sealed class DestinationTypeDestinationEndpointFilter : OpenStringEnum<DestinationTypeDestinationEndpointFilter>
{
    private DestinationTypeDestinationEndpointFilter(string value) : base(value)
    {
    }

    public static readonly DestinationTypeDestinationEndpointFilter Standard = new("STANDARD");

    public static readonly DestinationTypeDestinationEndpointFilter RouterInput = new("ROUTER_INPUT");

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
