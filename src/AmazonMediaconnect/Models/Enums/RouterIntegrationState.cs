using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates if router integration is enabled or disabled on the flow output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RouterIntegrationState>))]
public sealed class RouterIntegrationState : OpenStringEnum<RouterIntegrationState>
{
    private RouterIntegrationState(string value) : base(value)
    {
    }

    public static readonly RouterIntegrationState Enabled = new("ENABLED");

    public static readonly RouterIntegrationState Disabled = new("DISABLED");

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
