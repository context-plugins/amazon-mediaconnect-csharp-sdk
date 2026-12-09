using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates whether to enable or disable router integration when setting a flow source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RouterIntegrationStateSetSourceRequest>))]
public sealed class RouterIntegrationStateSetSourceRequest : OpenStringEnum<RouterIntegrationStateSetSourceRequest>
{
    private RouterIntegrationStateSetSourceRequest(string value) : base(value)
    {
    }

    public static readonly RouterIntegrationStateSetSourceRequest Enabled = new("ENABLED");

    public static readonly RouterIntegrationStateSetSourceRequest Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
