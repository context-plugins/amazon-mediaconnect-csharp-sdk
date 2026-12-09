using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The desired state for the bridge.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DesiredStateV1BridgesStateRequest>))]
public sealed class DesiredStateV1BridgesStateRequest : OpenStringEnum<DesiredStateV1BridgesStateRequest>
{
    private DesiredStateV1BridgesStateRequest(string value) : base(value)
    {
    }

    public static readonly DesiredStateV1BridgesStateRequest Active = new("ACTIVE");

    public static readonly DesiredStateV1BridgesStateRequest Standby = new("STANDBY");

    public static readonly DesiredStateV1BridgesStateRequest Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onStandby,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Standby => onStandby(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onStandby, Action onDeleted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Standby) onStandby();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
