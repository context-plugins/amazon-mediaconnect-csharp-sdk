using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The current status of the gateway.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GatewayState>))]
public sealed class GatewayState : OpenStringEnum<GatewayState>
{
    private GatewayState(string value) : base(value)
    {
    }

    public static readonly GatewayState Creating = new("CREATING");

    public static readonly GatewayState Active = new("ACTIVE");

    public static readonly GatewayState Updating = new("UPDATING");

    public static readonly GatewayState Error = new("ERROR");

    public static readonly GatewayState Deleting = new("DELETING");

    public static readonly GatewayState Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onError,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Error => onError(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onError,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Error) onError();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
