using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates if router integration is enabled or disabled on the flow source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RouterIntegrationStateSource>))]
public sealed class RouterIntegrationStateSource : OpenStringEnum<RouterIntegrationStateSource>
{
    private RouterIntegrationStateSource(string value) : base(value)
    {
    }

    public static readonly RouterIntegrationStateSource Enabled = new("ENABLED");

    public static readonly RouterIntegrationStateSource Disabled = new("DISABLED");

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
