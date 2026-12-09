using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The mode for determining source priority in failover configurations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourcePriorityMode>))]
public sealed class SourcePriorityMode : OpenStringEnum<SourcePriorityMode>
{
    private SourcePriorityMode(string value) : base(value)
    {
    }

    public static readonly SourcePriorityMode NoPriority = new("NO_PRIORITY");

    public static readonly SourcePriorityMode PrimarySecondary = new("PRIMARY_SECONDARY");

    public TResult Match<TResult>(Func<TResult> onNoPriority,
        Func<TResult> onPrimarySecondary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoPriority => onNoPriority(),
            _ when this == PrimarySecondary => onPrimarySecondary(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoPriority, Action onPrimarySecondary, Action<string> otherwise)
    {
        if (this == NoPriority) onNoPriority();
        else if (this == PrimarySecondary) onPrimarySecondary();
        else otherwise(Value);
    }
}
