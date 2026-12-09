using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The type of the router output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputType>))]
public sealed class OutputType : OpenStringEnum<OutputType>
{
    private OutputType(string value) : base(value)
    {
    }

    public static readonly OutputType Standard = new("STANDARD");

    public static readonly OutputType MediaconnectFlow = new("MEDIACONNECT_FLOW");

    public static readonly OutputType MedialiveInput = new("MEDIALIVE_INPUT");

    public static readonly OutputType SourceEndpoint = new("SOURCE_ENDPOINT");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onMediaconnectFlow,
        Func<TResult> onMedialiveInput,
        Func<TResult> onSourceEndpoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == MediaconnectFlow => onMediaconnectFlow(),
            _ when this == MedialiveInput => onMedialiveInput(),
            _ when this == SourceEndpoint => onSourceEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard,
        Action onMediaconnectFlow,
        Action onMedialiveInput,
        Action onSourceEndpoint,
        Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == MediaconnectFlow) onMediaconnectFlow();
        else if (this == MedialiveInput) onMedialiveInput();
        else if (this == SourceEndpoint) onSourceEndpoint();
        else otherwise(Value);
    }
}
