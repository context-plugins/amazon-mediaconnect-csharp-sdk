using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The encoding range of the video.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RangeEnum>))]
public sealed class RangeEnum : OpenStringEnum<RangeEnum>
{
    private RangeEnum(string value) : base(value)
    {
    }

    public static readonly RangeEnum Narrow = new("NARROW");

    public static readonly RangeEnum Full = new("FULL");

    public static readonly RangeEnum Fullprotect = new("FULLPROTECT");

    public TResult Match<TResult>(Func<TResult> onNarrow,
        Func<TResult> onFull,
        Func<TResult> onFullprotect,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Narrow => onNarrow(),
            _ when this == Full => onFull(),
            _ when this == Fullprotect => onFullprotect(),
            _ => otherwise(Value)
        };

    public void Match(Action onNarrow, Action onFull, Action onFullprotect, Action<string> otherwise)
    {
        if (this == Narrow) onNarrow();
        else if (this == Full) onFull();
        else if (this == Fullprotect) onFullprotect();
        else otherwise(Value);
    }
}
