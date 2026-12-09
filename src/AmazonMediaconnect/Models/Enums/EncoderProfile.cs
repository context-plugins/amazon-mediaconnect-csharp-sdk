using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// A setting on the encoder that drives compression settings. This property only applies to video media streams associated with outputs that use the ST 2110 JPEG XS protocol, with a flow source that uses the CDI protocol.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncoderProfile>))]
public sealed class EncoderProfile : OpenStringEnum<EncoderProfile>
{
    private EncoderProfile(string value) : base(value)
    {
    }

    public static readonly EncoderProfile Main = new("main");

    public static readonly EncoderProfile High = new("high");

    public TResult Match<TResult>(Func<TResult> onMain, Func<TResult> onHigh, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Main => onMain(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onMain, Action onHigh, Action<string> otherwise)
    {
        if (this == Main) onMain();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
