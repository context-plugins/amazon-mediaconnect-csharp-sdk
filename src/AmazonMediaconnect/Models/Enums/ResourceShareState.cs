using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The sharing state of the destination endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceShareState>))]
public sealed class ResourceShareState : OpenStringEnum<ResourceShareState>
{
    private ResourceShareState(string value) : base(value)
    {
    }

    public static readonly ResourceShareState Shared = new("SHARED");

    public static readonly ResourceShareState Unshared = new("UNSHARED");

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
