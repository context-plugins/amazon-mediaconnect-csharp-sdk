using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// A day of a week when the maintenance will happen. Use Monday/Tuesday/Wednesday/Thursday/Friday/Saturday/Sunday.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaintenanceDayMaintenance>))]
public sealed class MaintenanceDayMaintenance : OpenStringEnum<MaintenanceDayMaintenance>
{
    private MaintenanceDayMaintenance(string value) : base(value)
    {
    }

    public static readonly MaintenanceDayMaintenance Monday = new("Monday");

    public static readonly MaintenanceDayMaintenance Tuesday = new("Tuesday");

    public static readonly MaintenanceDayMaintenance Wednesday = new("Wednesday");

    public static readonly MaintenanceDayMaintenance Thursday = new("Thursday");

    public static readonly MaintenanceDayMaintenance Friday = new("Friday");

    public static readonly MaintenanceDayMaintenance Saturday = new("Saturday");

    public static readonly MaintenanceDayMaintenance Sunday = new("Sunday");

    public TResult Match<TResult>(Func<TResult> onMonday,
        Func<TResult> onTuesday,
        Func<TResult> onWednesday,
        Func<TResult> onThursday,
        Func<TResult> onFriday,
        Func<TResult> onSaturday,
        Func<TResult> onSunday,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Monday => onMonday(),
            _ when this == Tuesday => onTuesday(),
            _ when this == Wednesday => onWednesday(),
            _ when this == Thursday => onThursday(),
            _ when this == Friday => onFriday(),
            _ when this == Saturday => onSaturday(),
            _ when this == Sunday => onSunday(),
            _ => otherwise(Value)
        };

    public void Match(Action onMonday,
        Action onTuesday,
        Action onWednesday,
        Action onThursday,
        Action onFriday,
        Action onSaturday,
        Action onSunday,
        Action<string> otherwise)
    {
        if (this == Monday) onMonday();
        else if (this == Tuesday) onTuesday();
        else if (this == Wednesday) onWednesday();
        else if (this == Thursday) onThursday();
        else if (this == Friday) onFriday();
        else if (this == Saturday) onSaturday();
        else if (this == Sunday) onSunday();
        else otherwise(Value);
    }
}
