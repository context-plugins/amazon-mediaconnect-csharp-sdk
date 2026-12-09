using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Specifies whether the router input can be assigned to outputs in different Regions. REGIONAL (default) - connects only to outputs in same Region. GLOBAL - connects to outputs in any Region.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoutingScopeV1RouterInputRequest>))]
public sealed class RoutingScopeV1RouterInputRequest : OpenStringEnum<RoutingScopeV1RouterInputRequest>
{
    private RoutingScopeV1RouterInputRequest(string value) : base(value)
    {
    }

    public static readonly RoutingScopeV1RouterInputRequest Regional = new("REGIONAL");

    public static readonly RoutingScopeV1RouterInputRequest Global = new("GLOBAL");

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
