using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RoutingScopeRouterOutputFilter>))]
public sealed class RoutingScopeRouterOutputFilter : OpenStringEnum<RoutingScopeRouterOutputFilter>
{
    private RoutingScopeRouterOutputFilter(string value) : base(value)
    {
    }

    public static readonly RoutingScopeRouterOutputFilter Regional = new("REGIONAL");

    public static readonly RoutingScopeRouterOutputFilter Global = new("GLOBAL");

    public TResult Match<TResult>(Func<TResult> onRegional, Func<TResult> onGlobal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Regional => onRegional(),
            _ when this == Global => onGlobal(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegional, Action onGlobal, Action<string> otherwise)
    {
        if (this == Regional) onRegional();
        else if (this == Global) onGlobal();
        else otherwise(Value);
    }
}
