using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The status of the instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceState>))]
public sealed class InstanceState : OpenStringEnum<InstanceState>
{
    private InstanceState(string value) : base(value)
    {
    }

    public static readonly InstanceState Registering = new("REGISTERING");

    public static readonly InstanceState Active = new("ACTIVE");

    public static readonly InstanceState Deregistering = new("DEREGISTERING");

    public static readonly InstanceState Deregistered = new("DEREGISTERED");

    public static readonly InstanceState RegistrationError = new("REGISTRATION_ERROR");

    public static readonly InstanceState DeregistrationError = new("DEREGISTRATION_ERROR");

    public TResult Match<TResult>(Func<TResult> onRegistering,
        Func<TResult> onActive,
        Func<TResult> onDeregistering,
        Func<TResult> onDeregistered,
        Func<TResult> onRegistrationError,
        Func<TResult> onDeregistrationError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Registering => onRegistering(),
            _ when this == Active => onActive(),
            _ when this == Deregistering => onDeregistering(),
            _ when this == Deregistered => onDeregistered(),
            _ when this == RegistrationError => onRegistrationError(),
            _ when this == DeregistrationError => onDeregistrationError(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegistering,
        Action onActive,
        Action onDeregistering,
        Action onDeregistered,
        Action onRegistrationError,
        Action onDeregistrationError,
        Action<string> otherwise)
    {
        if (this == Registering) onRegistering();
        else if (this == Active) onActive();
        else if (this == Deregistering) onDeregistering();
        else if (this == Deregistered) onDeregistered();
        else if (this == RegistrationError) onRegistrationError();
        else if (this == DeregistrationError) onDeregistrationError();
        else otherwise(Value);
    }
}
