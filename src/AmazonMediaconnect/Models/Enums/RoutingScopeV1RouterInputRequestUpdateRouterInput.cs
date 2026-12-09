using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Specifies whether the router input can be assigned to outputs in different Regions. REGIONAL (default) - can be assigned only to outputs in the same Region. GLOBAL - can be assigned to outputs in any Region.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoutingScopeV1RouterInputRequestUpdateRouterInput>))]
public sealed class RoutingScopeV1RouterInputRequestUpdateRouterInput : OpenStringEnum<RoutingScopeV1RouterInputRequestUpdateRouterInput>
{
    private RoutingScopeV1RouterInputRequestUpdateRouterInput(string value) : base(value)
    {
    }

    public static readonly RoutingScopeV1RouterInputRequestUpdateRouterInput Regional = new("REGIONAL");

    public static readonly RoutingScopeV1RouterInputRequestUpdateRouterInput Global = new("GLOBAL");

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
