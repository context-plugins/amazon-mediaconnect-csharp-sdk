using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates whether the router output is configured for Regional or global routing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoutingScopeVariantOnvndg>))]
public sealed class RoutingScopeVariantOnvndg : OpenStringEnum<RoutingScopeVariantOnvndg>
{
    private RoutingScopeVariantOnvndg(string value) : base(value)
    {
    }

    public static readonly RoutingScopeVariantOnvndg Regional = new("REGIONAL");

    public static readonly RoutingScopeVariantOnvndg Global = new("GLOBAL");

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
