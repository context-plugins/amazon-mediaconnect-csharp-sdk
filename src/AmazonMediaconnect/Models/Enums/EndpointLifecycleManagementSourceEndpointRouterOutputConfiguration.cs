using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The entity that manages the lifecycle of the associated source endpoint. Valid values include the following: MANAGED – MediaConnect manages the lifecycle of the associated source endpoint. UNMANAGED – You manage the lifecycle of the associated source endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndpointLifecycleManagementSourceEndpointRouterOutputConfiguration>))]
public sealed class EndpointLifecycleManagementSourceEndpointRouterOutputConfiguration : OpenStringEnum<EndpointLifecycleManagementSourceEndpointRouterOutputConfiguration>
{
    private EndpointLifecycleManagementSourceEndpointRouterOutputConfiguration(string value) : base(value)
    {
    }

    public static readonly EndpointLifecycleManagementSourceEndpointRouterOutputConfiguration Managed = new("MANAGED");

    public static readonly EndpointLifecycleManagementSourceEndpointRouterOutputConfiguration Unmanaged = new(
        "UNMANAGED");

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
