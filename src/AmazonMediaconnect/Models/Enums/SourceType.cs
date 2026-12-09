using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of source. This value is either owned (originated somewhere other than an MediaConnect flow owned by another Amazon Web Services account) or entitled (originated at a MediaConnect flow owned by another Amazon Web Services account).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceType>))]
public sealed class SourceType : OpenStringEnum<SourceType>
{
    private SourceType(string value) : base(value)
    {
    }

    public static readonly SourceType Owned = new("OWNED");

    public static readonly SourceType Entitled = new("ENTITLED");

    public TResult Match<TResult>(Func<TResult> onOwned, Func<TResult> onEntitled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Owned => onOwned(),
            _ when this == Entitled => onEntitled(),
            _ => otherwise(Value)
        };

    public void Match(Action onOwned, Action onEntitled, Action<string> otherwise)
    {
        if (this == Owned) onOwned();
        else if (this == Entitled) onEntitled();
        else otherwise(Value);
    }
}
