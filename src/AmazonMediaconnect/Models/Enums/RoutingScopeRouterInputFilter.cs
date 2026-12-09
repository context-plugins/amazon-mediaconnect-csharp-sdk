using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RoutingScopeRouterInputFilter>))]
public sealed class RoutingScopeRouterInputFilter : OpenStringEnum<RoutingScopeRouterInputFilter>
{
    private RoutingScopeRouterInputFilter(string value) : base(value)
    {
    }

    public static readonly RoutingScopeRouterInputFilter Regional = new("REGIONAL");

    public static readonly RoutingScopeRouterInputFilter Global = new("GLOBAL");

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
