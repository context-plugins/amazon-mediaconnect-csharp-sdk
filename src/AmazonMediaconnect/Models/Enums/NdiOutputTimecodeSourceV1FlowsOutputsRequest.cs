using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// Controls how MediaConnect generates timecodes for NDI output frames. If you don't specify this field, MediaConnect leaves the value unchanged. EMBEDDED_TIMECODE - Preserves timecodes from the input transport stream. The timecodes must be embedded in the video stream as SEI timing messages. If no embedded timecode is detected, MediaConnect uses the UTC system time instead. UTC_SYSTEM_TIME - Generates timecodes based on the system clock time when each frame is sent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NdiOutputTimecodeSourceV1FlowsOutputsRequest>))]
public sealed class NdiOutputTimecodeSourceV1FlowsOutputsRequest : OpenStringEnum<NdiOutputTimecodeSourceV1FlowsOutputsRequest>
{
    private NdiOutputTimecodeSourceV1FlowsOutputsRequest(string value) : base(value)
    {
    }

    public static readonly NdiOutputTimecodeSourceV1FlowsOutputsRequest EmbeddedTimecode = new("EMBEDDED_TIMECODE");

    public static readonly NdiOutputTimecodeSourceV1FlowsOutputsRequest UtcSystemTime = new("UTC_SYSTEM_TIME");

    public TResult Match<TResult>(Func<TResult> onEmbeddedTimecode,
        Func<TResult> onUtcSystemTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EmbeddedTimecode => onEmbeddedTimecode(),
            _ when this == UtcSystemTime => onUtcSystemTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmbeddedTimecode, Action onUtcSystemTime, Action<string> otherwise)
    {
        if (this == EmbeddedTimecode) onEmbeddedTimecode();
        else if (this == UtcSystemTime) onUtcSystemTime();
        else otherwise(Value);
    }
}
