using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The updated tier level for the router output. The tier sets the maximum bitrate, in Mbps, for the router output. Valid values include the following: OUTPUT_20 – 20 Mbps OUTPUT_50 – 50 Mbps OUTPUT_100 – 100 Mbps OUTPUT_250 – 250 Mbps OUTPUT_500 – 500 Mbps The 250 Mbps and 500 Mbps tiers are high-bitrate tiers that support TR-07 (JPEG XS) workflows.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TierV1RouterOutputRequest>))]
public sealed class TierV1RouterOutputRequest : OpenStringEnum<TierV1RouterOutputRequest>
{
    private TierV1RouterOutputRequest(string value) : base(value)
    {
    }

    public static readonly TierV1RouterOutputRequest Output100 = new("OUTPUT_100");

    public static readonly TierV1RouterOutputRequest Output50 = new("OUTPUT_50");

    public static readonly TierV1RouterOutputRequest Output20 = new("OUTPUT_20");

    public static readonly TierV1RouterOutputRequest Output500 = new("OUTPUT_500");

    public static readonly TierV1RouterOutputRequest Output250 = new("OUTPUT_250");

    public TResult Match<TResult>(Func<TResult> onOutput100,
        Func<TResult> onOutput50,
        Func<TResult> onOutput20,
        Func<TResult> onOutput500,
        Func<TResult> onOutput250,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Output100 => onOutput100(),
            _ when this == Output50 => onOutput50(),
            _ when this == Output20 => onOutput20(),
            _ when this == Output500 => onOutput500(),
            _ when this == Output250 => onOutput250(),
            _ => otherwise(Value)
        };

    public void Match(Action onOutput100,
        Action onOutput50,
        Action onOutput20,
        Action onOutput500,
        Action onOutput250,
        Action<string> otherwise)
    {
        if (this == Output100) onOutput100();
        else if (this == Output50) onOutput50();
        else if (this == Output20) onOutput20();
        else if (this == Output500) onOutput500();
        else if (this == Output250) onOutput250();
        else otherwise(Value);
    }
}
