using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The status of the flow when the StopFlow process begins.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStopFlowResponse>))]
public sealed class StatusStopFlowResponse : OpenStringEnum<StatusStopFlowResponse>
{
    private StatusStopFlowResponse(string value) : base(value)
    {
    }

    public static readonly StatusStopFlowResponse Standby = new("STANDBY");

    public static readonly StatusStopFlowResponse Active = new("ACTIVE");

    public static readonly StatusStopFlowResponse Updating = new("UPDATING");

    public static readonly StatusStopFlowResponse Deleting = new("DELETING");

    public static readonly StatusStopFlowResponse Starting = new("STARTING");

    public static readonly StatusStopFlowResponse Stopping = new("STOPPING");

    public static readonly StatusStopFlowResponse Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onStandby,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onStarting,
        Func<TResult> onStopping,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standby => onStandby(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Starting => onStarting(),
            _ when this == Stopping => onStopping(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandby,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action onStarting,
        Action onStopping,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Standby) onStandby();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Starting) onStarting();
        else if (this == Stopping) onStopping();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
