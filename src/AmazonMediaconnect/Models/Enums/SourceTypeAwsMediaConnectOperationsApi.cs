using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of the source endpoint. Valid values include the following: STANDARD – A source endpoint that represents an external source over a standard protocol, such as RTP, RIST, or SRT. ROUTER_OUTPUT – A source endpoint that represents a router output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTypeAwsMediaConnectOperationsApi>))]
public sealed class SourceTypeAwsMediaConnectOperationsApi : OpenStringEnum<SourceTypeAwsMediaConnectOperationsApi>
{
    private SourceTypeAwsMediaConnectOperationsApi(string value) : base(value)
    {
    }

    public static readonly SourceTypeAwsMediaConnectOperationsApi Standard = new("STANDARD");

    public static readonly SourceTypeAwsMediaConnectOperationsApi RouterOutput = new("ROUTER_OUTPUT");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onRouterOutput,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == RouterOutput => onRouterOutput(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onRouterOutput, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == RouterOutput) onRouterOutput();
        else otherwise(Value);
    }
}
