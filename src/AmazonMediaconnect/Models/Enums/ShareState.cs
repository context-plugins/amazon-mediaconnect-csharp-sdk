using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The sharing state of the endpoint. Valid values include the following: SHARED – The endpoint is shared with one or more accounts. UNSHARED – The endpoint is not shared with other accounts.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ShareState>))]
public sealed class ShareState : OpenStringEnum<ShareState>
{
    private ShareState(string value) : base(value)
    {
    }

    public static readonly ShareState Shared = new("SHARED");

    public static readonly ShareState Unshared = new("UNSHARED");

    public TResult Match<TResult>(Func<TResult> onShared, Func<TResult> onUnshared, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Shared => onShared(),
            _ when this == Unshared => onUnshared(),
            _ => otherwise(Value)
        };

    public void Match(Action onShared, Action onUnshared, Action<string> otherwise)
    {
        if (this == Shared) onShared();
        else if (this == Unshared) onUnshared();
        else otherwise(Value);
    }
}
