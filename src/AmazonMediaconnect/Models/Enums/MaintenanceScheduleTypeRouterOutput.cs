using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of maintenance schedule currently in effect for this router output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaintenanceScheduleTypeRouterOutput>))]
public sealed class MaintenanceScheduleTypeRouterOutput : OpenStringEnum<MaintenanceScheduleTypeRouterOutput>
{
    private MaintenanceScheduleTypeRouterOutput(string value) : base(value)
    {
    }

    public static readonly MaintenanceScheduleTypeRouterOutput Window = new("WINDOW");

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
