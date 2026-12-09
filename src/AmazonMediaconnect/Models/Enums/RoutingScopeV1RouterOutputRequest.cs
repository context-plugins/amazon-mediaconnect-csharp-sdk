using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Specifies whether the router output can take inputs that are in different Regions. REGIONAL (default) - can only take inputs from same Region. GLOBAL - can take inputs from any Region.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoutingScopeV1RouterOutputRequest>))]
public sealed class RoutingScopeV1RouterOutputRequest : OpenStringEnum<RoutingScopeV1RouterOutputRequest>
{
    private RoutingScopeV1RouterOutputRequest(string value) : base(value)
    {
    }

    public static readonly RoutingScopeV1RouterOutputRequest Regional = new("REGIONAL");

    public static readonly RoutingScopeV1RouterOutputRequest Global = new("GLOBAL");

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
