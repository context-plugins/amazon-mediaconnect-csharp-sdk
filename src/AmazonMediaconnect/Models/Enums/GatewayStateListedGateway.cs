using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The status of the gateway.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GatewayStateListedGateway>))]
public sealed class GatewayStateListedGateway : OpenStringEnum<GatewayStateListedGateway>
{
    private GatewayStateListedGateway(string value) : base(value)
    {
    }

    public static readonly GatewayStateListedGateway Creating = new("CREATING");

    public static readonly GatewayStateListedGateway Active = new("ACTIVE");

    public static readonly GatewayStateListedGateway Updating = new("UPDATING");

    public static readonly GatewayStateListedGateway Error = new("ERROR");

    public static readonly GatewayStateListedGateway Deleting = new("DELETING");

    public static readonly GatewayStateListedGateway Deleted = new("DELETED");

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
