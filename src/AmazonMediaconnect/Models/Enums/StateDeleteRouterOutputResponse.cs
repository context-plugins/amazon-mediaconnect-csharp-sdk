using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The current state of the deleted router output, indicating where it is in the deletion process.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateDeleteRouterOutputResponse>))]
public sealed class StateDeleteRouterOutputResponse : OpenStringEnum<StateDeleteRouterOutputResponse>
{
    private StateDeleteRouterOutputResponse(string value) : base(value)
    {
    }

    public static readonly StateDeleteRouterOutputResponse Creating = new("CREATING");

    public static readonly StateDeleteRouterOutputResponse Standby = new("STANDBY");

    public static readonly StateDeleteRouterOutputResponse Starting = new("STARTING");

    public static readonly StateDeleteRouterOutputResponse Active = new("ACTIVE");

    public static readonly StateDeleteRouterOutputResponse Stopping = new("STOPPING");

    public static readonly StateDeleteRouterOutputResponse Deleting = new("DELETING");

    public static readonly StateDeleteRouterOutputResponse Updating = new("UPDATING");

    public static readonly StateDeleteRouterOutputResponse Error = new("ERROR");

    public static readonly StateDeleteRouterOutputResponse Recovering = new("RECOVERING");

    public static readonly StateDeleteRouterOutputResponse Migrating = new("MIGRATING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onStandby,
        Func<TResult> onStarting,
        Func<TResult> onActive,
        Func<TResult> onStopping,
        Func<TResult> onDeleting,
        Func<TResult> onUpdating,
        Func<TResult> onError,
        Func<TResult> onRecovering,
        Func<TResult> onMigrating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Standby => onStandby(),
            _ when this == Starting => onStarting(),
            _ when this == Active => onActive(),
            _ when this == Stopping => onStopping(),
            _ when this == Deleting => onDeleting(),
            _ when this == Updating => onUpdating(),
            _ when this == Error => onError(),
            _ when this == Recovering => onRecovering(),
            _ when this == Migrating => onMigrating(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onStandby,
        Action onStarting,
        Action onActive,
        Action onStopping,
        Action onDeleting,
        Action onUpdating,
        Action onError,
        Action onRecovering,
        Action onMigrating,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Standby) onStandby();
        else if (this == Starting) onStarting();
        else if (this == Active) onActive();
        else if (this == Stopping) onStopping();
        else if (this == Deleting) onDeleting();
        else if (this == Updating) onUpdating();
        else if (this == Error) onError();
        else if (this == Recovering) onRecovering();
        else if (this == Migrating) onMigrating();
        else otherwise(Value);
    }
}
