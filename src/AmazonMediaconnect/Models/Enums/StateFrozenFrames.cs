using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates whether the FrozenFrames metric is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateFrozenFrames>))]
public sealed class StateFrozenFrames : OpenStringEnum<StateFrozenFrames>
{
    private StateFrozenFrames(string value) : base(value)
    {
    }

    public static readonly StateFrozenFrames Enabled = new("ENABLED");

    public static readonly StateFrozenFrames Disabled = new("DISABLED");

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
