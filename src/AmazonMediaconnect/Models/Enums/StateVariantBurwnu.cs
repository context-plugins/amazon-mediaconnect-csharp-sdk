using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The state of source failover on the flow. If the state is inactive, the flow can have only one source. If the state is active, the flow can have one or two sources.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateVariantBurwnu>))]
public sealed class StateVariantBurwnu : OpenStringEnum<StateVariantBurwnu>
{
    private StateVariantBurwnu(string value) : base(value)
    {
    }

    public static readonly StateVariantBurwnu Enabled = new("ENABLED");

    public static readonly StateVariantBurwnu Disabled = new("DISABLED");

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
