using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The state of the association between the router input and output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoutedStateTakeRouterInputResponse>))]
public sealed class RoutedStateTakeRouterInputResponse : OpenStringEnum<RoutedStateTakeRouterInputResponse>
{
    private RoutedStateTakeRouterInputResponse(string value) : base(value)
    {
    }

    public static readonly RoutedStateTakeRouterInputResponse Routed = new("ROUTED");

    public static readonly RoutedStateTakeRouterInputResponse Routing = new("ROUTING");

    public static readonly RoutedStateTakeRouterInputResponse Unrouted = new("UNROUTED");

    public TResult Match<TResult>(Func<TResult> onRouted,
        Func<TResult> onRouting,
        Func<TResult> onUnrouted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Routed => onRouted(),
            _ when this == Routing => onRouting(),
            _ when this == Unrouted => onUnrouted(),
            _ => otherwise(Value)
        };

    public void Match(Action onRouted, Action onRouting, Action onUnrouted, Action<string> otherwise)
    {
        if (this == Routed) onRouted();
        else if (this == Routing) onRouting();
        else if (this == Unrouted) onUnrouted();
        else otherwise(Value);
    }
}
