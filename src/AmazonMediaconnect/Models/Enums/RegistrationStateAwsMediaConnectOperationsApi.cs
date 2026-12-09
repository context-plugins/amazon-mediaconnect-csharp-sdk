using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The registration state of the source endpoint. Valid values include the following: REGISTERED – The source endpoint is registered and ready to use. REGISTERING – MediaConnect is registering the source endpoint. DEREGISTERING – MediaConnect is deregistering the source endpoint. REGISTRATION_FAILED – MediaConnect couldn't register the source endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegistrationStateAwsMediaConnectOperationsApi>))]
public sealed class RegistrationStateAwsMediaConnectOperationsApi : OpenStringEnum<RegistrationStateAwsMediaConnectOperationsApi>
{
    private RegistrationStateAwsMediaConnectOperationsApi(string value) : base(value)
    {
    }

    public static readonly RegistrationStateAwsMediaConnectOperationsApi Registered = new("REGISTERED");

    public static readonly RegistrationStateAwsMediaConnectOperationsApi Registering = new("REGISTERING");

    public static readonly RegistrationStateAwsMediaConnectOperationsApi Deregistering = new("DEREGISTERING");

    public static readonly RegistrationStateAwsMediaConnectOperationsApi RegistrationFailed = new(
        "REGISTRATION_FAILED");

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
