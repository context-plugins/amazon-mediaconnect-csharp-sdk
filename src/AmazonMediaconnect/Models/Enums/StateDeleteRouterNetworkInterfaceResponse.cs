using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The current state of the deleted router network interface, indicating where it is in the deletion process.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateDeleteRouterNetworkInterfaceResponse>))]
public sealed class StateDeleteRouterNetworkInterfaceResponse : OpenStringEnum<StateDeleteRouterNetworkInterfaceResponse>
{
    private StateDeleteRouterNetworkInterfaceResponse(string value) : base(value)
    {
    }

    public static readonly StateDeleteRouterNetworkInterfaceResponse Creating = new("CREATING");

    public static readonly StateDeleteRouterNetworkInterfaceResponse Active = new("ACTIVE");

    public static readonly StateDeleteRouterNetworkInterfaceResponse Updating = new("UPDATING");

    public static readonly StateDeleteRouterNetworkInterfaceResponse Deleting = new("DELETING");

    public static readonly StateDeleteRouterNetworkInterfaceResponse Error = new("ERROR");

    public static readonly StateDeleteRouterNetworkInterfaceResponse Recovering = new("RECOVERING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onError,
        Func<TResult> onRecovering,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Error => onError(),
            _ when this == Recovering => onRecovering(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action onError,
        Action onRecovering,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Error) onError();
        else if (this == Recovering) onRecovering();
        else otherwise(Value);
    }
}
