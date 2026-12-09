using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The registration state of the destination endpoint. Valid values include the following: REGISTERED – The destination endpoint is registered and ready to use. REGISTERING – MediaConnect is registering the destination endpoint. DEREGISTERING – MediaConnect is deregistering the destination endpoint. REGISTRATION_FAILED – MediaConnect couldn't register the destination endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegistrationState>))]
public sealed class RegistrationState : OpenStringEnum<RegistrationState>
{
    private RegistrationState(string value) : base(value)
    {
    }

    public static readonly RegistrationState Registered = new("REGISTERED");

    public static readonly RegistrationState Registering = new("REGISTERING");

    public static readonly RegistrationState Deregistering = new("DEREGISTERING");

    public static readonly RegistrationState RegistrationFailed = new("REGISTRATION_FAILED");

    public TResult Match<TResult>(Func<TResult> onRegistered,
        Func<TResult> onRegistering,
        Func<TResult> onDeregistering,
        Func<TResult> onRegistrationFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Registered => onRegistered(),
            _ when this == Registering => onRegistering(),
            _ when this == Deregistering => onDeregistering(),
            _ when this == RegistrationFailed => onRegistrationFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegistered,
        Action onRegistering,
        Action onDeregistering,
        Action onRegistrationFailed,
        Action<string> otherwise)
    {
        if (this == Registered) onRegistered();
        else if (this == Registering) onRegistering();
        else if (this == Deregistering) onDeregistering();
        else if (this == RegistrationFailed) onRegistrationFailed();
        else otherwise(Value);
    }
}
