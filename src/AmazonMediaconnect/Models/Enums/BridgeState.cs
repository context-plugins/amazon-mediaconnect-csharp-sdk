using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The state of the bridge.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BridgeState>))]
public sealed class BridgeState : OpenStringEnum<BridgeState>
{
    private BridgeState(string value) : base(value)
    {
    }

    public static readonly BridgeState Creating = new("CREATING");

    public static readonly BridgeState Standby = new("STANDBY");

    public static readonly BridgeState Starting = new("STARTING");

    public static readonly BridgeState Deploying = new("DEPLOYING");

    public static readonly BridgeState Active = new("ACTIVE");

    public static readonly BridgeState Stopping = new("STOPPING");

    public static readonly BridgeState Deleting = new("DELETING");

    public static readonly BridgeState Deleted = new("DELETED");

    public static readonly BridgeState StartFailed = new("START_FAILED");

    public static readonly BridgeState StartPending = new("START_PENDING");

    public static readonly BridgeState StopFailed = new("STOP_FAILED");

    public static readonly BridgeState Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onStandby,
        Func<TResult> onStarting,
        Func<TResult> onDeploying,
        Func<TResult> onActive,
        Func<TResult> onStopping,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onStartFailed,
        Func<TResult> onStartPending,
        Func<TResult> onStopFailed,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Standby => onStandby(),
            _ when this == Starting => onStarting(),
            _ when this == Deploying => onDeploying(),
            _ when this == Active => onActive(),
            _ when this == Stopping => onStopping(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == StartFailed => onStartFailed(),
            _ when this == StartPending => onStartPending(),
            _ when this == StopFailed => onStopFailed(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onStandby,
        Action onStarting,
        Action onDeploying,
        Action onActive,
        Action onStopping,
        Action onDeleting,
        Action onDeleted,
        Action onStartFailed,
        Action onStartPending,
        Action onStopFailed,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Standby) onStandby();
        else if (this == Starting) onStarting();
        else if (this == Deploying) onDeploying();
        else if (this == Active) onActive();
        else if (this == Stopping) onStopping();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == StartFailed) onStartFailed();
        else if (this == StartPending) onStartPending();
        else if (this == StopFailed) onStopFailed();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
