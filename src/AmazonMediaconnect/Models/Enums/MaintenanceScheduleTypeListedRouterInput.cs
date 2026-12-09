using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of maintenance schedule currently associated with the listed router input.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaintenanceScheduleTypeListedRouterInput>))]
public sealed class MaintenanceScheduleTypeListedRouterInput : OpenStringEnum<MaintenanceScheduleTypeListedRouterInput>
{
    private MaintenanceScheduleTypeListedRouterInput(string value) : base(value)
    {
    }

    public static readonly MaintenanceScheduleTypeListedRouterInput Window = new("WINDOW");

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
