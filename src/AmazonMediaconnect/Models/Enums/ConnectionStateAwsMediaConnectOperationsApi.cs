using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The connection state of the source endpoint. Valid values include the following: CONNECTED – The source endpoint is connected to a destination endpoint. DISCONNECTED – The source endpoint isn't connected to a destination endpoint. CONNECTING – The source endpoint is connecting to a destination endpoint. DISCONNECTING – The source endpoint is disconnecting from a destination endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionStateAwsMediaConnectOperationsApi>))]
public sealed class ConnectionStateAwsMediaConnectOperationsApi : OpenStringEnum<ConnectionStateAwsMediaConnectOperationsApi>
{
    private ConnectionStateAwsMediaConnectOperationsApi(string value) : base(value)
    {
    }

    public static readonly ConnectionStateAwsMediaConnectOperationsApi Connected = new("CONNECTED");

    public static readonly ConnectionStateAwsMediaConnectOperationsApi Disconnected = new("DISCONNECTED");

    public static readonly ConnectionStateAwsMediaConnectOperationsApi Connecting = new("CONNECTING");

    public static readonly ConnectionStateAwsMediaConnectOperationsApi Disconnecting = new("DISCONNECTING");

    public TResult Match<TResult>(Func<TResult> onConnected,
        Func<TResult> onDisconnected,
        Func<TResult> onConnecting,
        Func<TResult> onDisconnecting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Connected => onConnected(),
            _ when this == Disconnected => onDisconnected(),
            _ when this == Connecting => onConnecting(),
            _ when this == Disconnecting => onDisconnecting(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnected,
        Action onDisconnected,
        Action onConnecting,
        Action onDisconnecting,
        Action<string> otherwise)
    {
        if (this == Connected) onConnected();
        else if (this == Disconnected) onDisconnected();
        else if (this == Connecting) onConnecting();
        else if (this == Disconnecting) onDisconnecting();
        else otherwise(Value);
    }
}
