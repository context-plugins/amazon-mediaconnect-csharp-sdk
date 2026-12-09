using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Indicates whether the SilentAudio metric is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsMediaConnectFlowsApi>))]
public sealed class StateAwsMediaConnectFlowsApi : OpenStringEnum<StateAwsMediaConnectFlowsApi>
{
    private StateAwsMediaConnectFlowsApi(string value) : base(value)
    {
    }

    public static readonly StateAwsMediaConnectFlowsApi Enabled = new("ENABLED");

    public static readonly StateAwsMediaConnectFlowsApi Disabled = new("DISABLED");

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
