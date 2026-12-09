using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The entity that manages the lifecycle of the source endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LifecycleManagementAwsMediaConnectOperationsApi>))]
public sealed class LifecycleManagementAwsMediaConnectOperationsApi : OpenStringEnum<LifecycleManagementAwsMediaConnectOperationsApi>
{
    private LifecycleManagementAwsMediaConnectOperationsApi(string value) : base(value)
    {
    }

    public static readonly LifecycleManagementAwsMediaConnectOperationsApi Managed = new("MANAGED");

    public static readonly LifecycleManagementAwsMediaConnectOperationsApi Unmanaged = new("UNMANAGED");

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
