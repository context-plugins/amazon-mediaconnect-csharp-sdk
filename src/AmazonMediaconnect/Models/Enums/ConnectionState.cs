using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The connection state of the destination endpoint. Valid values include the following: CONNECTED – The destination endpoint is connected to a source endpoint. DISCONNECTED – The destination endpoint isn't connected to a source endpoint. CONNECTING – The destination endpoint is connecting to a source endpoint. DISCONNECTING – The destination endpoint is disconnecting from a source endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionState>))]
public sealed class ConnectionState : OpenStringEnum<ConnectionState>
{
    private ConnectionState(string value) : base(value)
    {
    }

    public static readonly ConnectionState Connected = new("CONNECTED");

    public static readonly ConnectionState Disconnected = new("DISCONNECTED");

    public static readonly ConnectionState Connecting = new("CONNECTING");

    public static readonly ConnectionState Disconnecting = new("DISCONNECTING");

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
