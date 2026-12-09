using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of maintenance schedule currently in effect for this router input.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaintenanceScheduleType>))]
public sealed class MaintenanceScheduleType : OpenStringEnum<MaintenanceScheduleType>
{
    private MaintenanceScheduleType(string value) : base(value)
    {
    }

    public static readonly MaintenanceScheduleType Window = new("WINDOW");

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
