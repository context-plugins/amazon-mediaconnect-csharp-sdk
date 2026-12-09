using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The updated tier level for the router input. The tier sets the maximum bitrate, in Mbps, for the router input. Valid values include the following: INPUT_20 – 20 Mbps INPUT_50 – 50 Mbps INPUT_100 – 100 Mbps INPUT_250 – 250 Mbps INPUT_500 – 500 Mbps The 250 Mbps and 500 Mbps tiers are high-bitrate tiers that support TR-07 (JPEG XS) workflows.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TierV1RouterInputRequest>))]
public sealed class TierV1RouterInputRequest : OpenStringEnum<TierV1RouterInputRequest>
{
    private TierV1RouterInputRequest(string value) : base(value)
    {
    }

    public static readonly TierV1RouterInputRequest Input100 = new("INPUT_100");

    public static readonly TierV1RouterInputRequest Input50 = new("INPUT_50");

    public static readonly TierV1RouterInputRequest Input20 = new("INPUT_20");

    public static readonly TierV1RouterInputRequest Input500 = new("INPUT_500");

    public static readonly TierV1RouterInputRequest Input250 = new("INPUT_250");

    public TResult Match<TResult>(Func<TResult> onInput100,
        Func<TResult> onInput50,
        Func<TResult> onInput20,
        Func<TResult> onInput500,
        Func<TResult> onInput250,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Input100 => onInput100(),
            _ when this == Input50 => onInput50(),
            _ when this == Input20 => onInput20(),
            _ when this == Input500 => onInput500(),
            _ when this == Input250 => onInput250(),
            _ => otherwise(Value)
        };

    public void Match(Action onInput100,
        Action onInput50,
        Action onInput20,
        Action onInput500,
        Action onInput250,
        Action<string> otherwise)
    {
        if (this == Input100) onInput100();
        else if (this == Input50) onInput50();
        else if (this == Input20) onInput20();
        else if (this == Input500) onInput500();
        else if (this == Input250) onInput250();
        else otherwise(Value);
    }
}
