using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of maintenance configuration applied to this router output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaintenanceTypeRouterOutput>))]
public sealed class MaintenanceTypeRouterOutput : OpenStringEnum<MaintenanceTypeRouterOutput>
{
    private MaintenanceTypeRouterOutput(string value) : base(value)
    {
    }

    public static readonly MaintenanceTypeRouterOutput PreferredDayTime = new("PREFERRED_DAY_TIME");

    public static readonly MaintenanceTypeRouterOutput Default = new("DEFAULT");

    public TResult Match<TResult>(Func<TResult> onPreferredDayTime,
        Func<TResult> onDefault,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PreferredDayTime => onPreferredDayTime(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreferredDayTime, Action onDefault, Action<string> otherwise)
    {
        if (this == PreferredDayTime) onPreferredDayTime();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
