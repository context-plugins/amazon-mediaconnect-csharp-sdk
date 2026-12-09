using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of the connected source endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceEndpointType>))]
public sealed class SourceEndpointType : OpenStringEnum<SourceEndpointType>
{
    private SourceEndpointType(string value) : base(value)
    {
    }

    public static readonly SourceEndpointType Standard = new("STANDARD");

    public static readonly SourceEndpointType RouterOutput = new("ROUTER_OUTPUT");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onRouterOutput,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == RouterOutput => onRouterOutput(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onRouterOutput, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == RouterOutput) onRouterOutput();
        else otherwise(Value);
    }
}
