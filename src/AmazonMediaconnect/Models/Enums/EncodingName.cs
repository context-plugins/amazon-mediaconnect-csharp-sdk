using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The format that was used to encode the data. For ancillary data streams, set the encoding name to smpte291. For audio streams, set the encoding name to pcm. For video, 2110 streams, set the encoding name to raw. For video, JPEG XS streams, set the encoding name to jxsv.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncodingName>))]
public sealed class EncodingName : OpenStringEnum<EncodingName>
{
    private EncodingName(string value) : base(value)
    {
    }

    public static readonly EncodingName Jxsv = new("jxsv");

    public static readonly EncodingName Raw = new("raw");

    public static readonly EncodingName Smpte291 = new("smpte291");

    public static readonly EncodingName Pcm = new("pcm");

    public TResult Match<TResult>(Func<TResult> onJxsv,
        Func<TResult> onRaw,
        Func<TResult> onSmpte291,
        Func<TResult> onPcm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Jxsv => onJxsv(),
            _ when this == Raw => onRaw(),
            _ when this == Smpte291 => onSmpte291(),
            _ when this == Pcm => onPcm(),
            _ => otherwise(Value)
        };

    public void Match(Action onJxsv, Action onRaw, Action onSmpte291, Action onPcm, Action<string> otherwise)
    {
        if (this == Jxsv) onJxsv();
        else if (this == Raw) onRaw();
        else if (this == Smpte291) onSmpte291();
        else if (this == Pcm) onPcm();
        else otherwise(Value);
    }
}
