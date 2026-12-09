using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The entity that manages the lifecycle of the destination endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LifecycleManagement>))]
public sealed class LifecycleManagement : OpenStringEnum<LifecycleManagement>
{
    private LifecycleManagement(string value) : base(value)
    {
    }

    public static readonly LifecycleManagement Managed = new("MANAGED");

    public static readonly LifecycleManagement Unmanaged = new("UNMANAGED");

    public TResult Match<TResult>(Func<TResult> onManaged,
        Func<TResult> onUnmanaged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Managed => onManaged(),
            _ when this == Unmanaged => onUnmanaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onManaged, Action onUnmanaged, Action<string> otherwise)
    {
        if (this == Managed) onManaged();
        else if (this == Unmanaged) onUnmanaged();
        else otherwise(Value);
    }
}
