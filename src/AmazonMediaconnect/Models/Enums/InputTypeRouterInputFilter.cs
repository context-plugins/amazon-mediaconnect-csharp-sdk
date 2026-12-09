using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InputTypeRouterInputFilter>))]
public sealed class InputTypeRouterInputFilter : OpenStringEnum<InputTypeRouterInputFilter>
{
    private InputTypeRouterInputFilter(string value) : base(value)
    {
    }

    public static readonly InputTypeRouterInputFilter Standard = new("STANDARD");

    public static readonly InputTypeRouterInputFilter Failover = new("FAILOVER");

    public static readonly InputTypeRouterInputFilter Merge = new("MERGE");

    public static readonly InputTypeRouterInputFilter MediaconnectFlow = new("MEDIACONNECT_FLOW");

    public static readonly InputTypeRouterInputFilter MedialiveChannel = new("MEDIALIVE_CHANNEL");

    public static readonly InputTypeRouterInputFilter DestinationEndpoint = new("DESTINATION_ENDPOINT");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onFailover,
        Func<TResult> onMerge,
        Func<TResult> onMediaconnectFlow,
        Func<TResult> onMedialiveChannel,
        Func<TResult> onDestinationEndpoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Failover => onFailover(),
            _ when this == Merge => onMerge(),
            _ when this == MediaconnectFlow => onMediaconnectFlow(),
            _ when this == MedialiveChannel => onMedialiveChannel(),
            _ when this == DestinationEndpoint => onDestinationEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard,
        Action onFailover,
        Action onMerge,
        Action onMediaconnectFlow,
        Action onMedialiveChannel,
        Action onDestinationEndpoint,
        Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Failover) onFailover();
        else if (this == Merge) onMerge();
        else if (this == MediaconnectFlow) onMediaconnectFlow();
        else if (this == MedialiveChannel) onMedialiveChannel();
        else if (this == DestinationEndpoint) onDestinationEndpoint();
        else otherwise(Value);
    }
}
