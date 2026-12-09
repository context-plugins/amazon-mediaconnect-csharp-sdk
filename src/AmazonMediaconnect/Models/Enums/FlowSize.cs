using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Determines the processing capacity and feature set of the flow.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlowSize>))]
public sealed class FlowSize : OpenStringEnum<FlowSize>
{
    private FlowSize(string value) : base(value)
    {
    }

    public static readonly FlowSize Medium = new("MEDIUM");

    public static readonly FlowSize Large = new("LARGE");

    public static readonly FlowSize Large4X = new("LARGE_4X");

    public TResult Match<TResult>(Func<TResult> onMedium,
        Func<TResult> onLarge,
        Func<TResult> onLarge4X,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Medium => onMedium(),
            _ when this == Large => onLarge(),
            _ when this == Large4X => onLarge4X(),
            _ => otherwise(Value)
        };

    public void Match(Action onMedium, Action onLarge, Action onLarge4X, Action<string> otherwise)
    {
        if (this == Medium) onMedium();
        else if (this == Large) onLarge();
        else if (this == Large4X) onLarge4X();
        else otherwise(Value);
    }
}
