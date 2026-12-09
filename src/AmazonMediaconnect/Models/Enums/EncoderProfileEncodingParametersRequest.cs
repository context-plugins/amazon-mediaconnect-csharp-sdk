using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// A setting on the encoder that drives compression settings. This property only applies to video media streams associated with outputs that use the ST 2110 JPEG XS protocol, if at least one source on the flow uses the CDI protocol.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncoderProfileEncodingParametersRequest>))]
public sealed class EncoderProfileEncodingParametersRequest : OpenStringEnum<EncoderProfileEncodingParametersRequest>
{
    private EncoderProfileEncodingParametersRequest(string value) : base(value)
    {
    }

    public static readonly EncoderProfileEncodingParametersRequest Main = new("main");

    public static readonly EncoderProfileEncodingParametersRequest High = new("high");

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
