using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of maintenance schedule currently associated with the listed router output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaintenanceScheduleTypeListedRouterOutput>))]
public sealed class MaintenanceScheduleTypeListedRouterOutput : OpenStringEnum<MaintenanceScheduleTypeListedRouterOutput>
{
    private MaintenanceScheduleTypeListedRouterOutput(string value) : base(value)
    {
    }

    public static readonly MaintenanceScheduleTypeListedRouterOutput Window = new("WINDOW");

    public TResult Match<TResult>(Func<TResult> onWindow, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Window => onWindow(),
            _ => otherwise(Value)
        };

    public void Match(Action onWindow, Action<string> otherwise)
    {
        if (this == Window) onWindow();
        else otherwise(Value);
    }
}
