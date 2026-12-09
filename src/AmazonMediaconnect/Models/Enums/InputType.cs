using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of the router input.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InputType>))]
public sealed class InputType : OpenStringEnum<InputType>
{
    private InputType(string value) : base(value)
    {
    }

    public static readonly InputType Standard = new("STANDARD");

    public static readonly InputType Failover = new("FAILOVER");

    public static readonly InputType Merge = new("MERGE");

    public static readonly InputType MediaconnectFlow = new("MEDIACONNECT_FLOW");

    public static readonly InputType MedialiveChannel = new("MEDIALIVE_CHANNEL");

    public static readonly InputType DestinationEndpoint = new("DESTINATION_ENDPOINT");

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
