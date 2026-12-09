using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates whether frozen frames detection is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateFrozenFramesConfiguration>))]
public sealed class StateFrozenFramesConfiguration : OpenStringEnum<StateFrozenFramesConfiguration>
{
    private StateFrozenFramesConfiguration(string value) : base(value)
    {
    }

    public static readonly StateFrozenFramesConfiguration Enabled = new("ENABLED");

    public static readonly StateFrozenFramesConfiguration Disabled = new("DISABLED");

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
