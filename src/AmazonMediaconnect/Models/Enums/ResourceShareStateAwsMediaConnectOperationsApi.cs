using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The sharing state of the source endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceShareStateAwsMediaConnectOperationsApi>))]
public sealed class ResourceShareStateAwsMediaConnectOperationsApi : OpenStringEnum<ResourceShareStateAwsMediaConnectOperationsApi>
{
    private ResourceShareStateAwsMediaConnectOperationsApi(string value) : base(value)
    {
    }

    public static readonly ResourceShareStateAwsMediaConnectOperationsApi Shared = new("SHARED");

    public static readonly ResourceShareStateAwsMediaConnectOperationsApi Unshared = new("UNSHARED");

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
