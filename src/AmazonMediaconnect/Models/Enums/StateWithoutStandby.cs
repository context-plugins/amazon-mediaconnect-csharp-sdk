using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The current state of the router network interface.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateWithoutStandby>))]
public sealed class StateWithoutStandby : OpenStringEnum<StateWithoutStandby>
{
    private StateWithoutStandby(string value) : base(value)
    {
    }

    public static readonly StateWithoutStandby Creating = new("CREATING");

    public static readonly StateWithoutStandby Active = new("ACTIVE");

    public static readonly StateWithoutStandby Updating = new("UPDATING");

    public static readonly StateWithoutStandby Deleting = new("DELETING");

    public static readonly StateWithoutStandby Error = new("ERROR");

    public static readonly StateWithoutStandby Recovering = new("RECOVERING");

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
