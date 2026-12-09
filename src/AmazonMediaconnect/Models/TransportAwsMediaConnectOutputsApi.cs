using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record TransportAwsMediaConnectOutputsApi
{
    /// <summary>
    /// The range of IP addresses that should be allowed to initiate output requests to this flow. These IP addresses should be in the form of a Classless Inter-Domain Routing (CIDR) block; for example, 10.0.0.0/16
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrAllowList")]
    public IReadOnlyList<string>? CidrAllowList { get; init; }

    /// <summary>
    /// The smoothing max bitrate (in bps) for RIST, RTP, and RTP-FEC streams.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxBitrate")]
    public int? MaxBitrate { get; init; }

    /// <summary>
    /// The maximum latency in milliseconds. This parameter applies only to RIST-based and Zixi-based streams.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxLatency")]
    public int? MaxLatency { get; init; }

    /// <summary>
    /// The size of the buffer (in milliseconds) to use to sync incoming source data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxSyncBuffer")]
    public int? MaxSyncBuffer { get; init; }

    /// <summary>
    /// The minimum latency in milliseconds for SRT-based streams. In streams that use the SRT protocol, this value that you set on your MediaConnect source or output represents the minimal potential latency of that connection. The latency of the stream is set to the highest number between the sender’s minimum latency and the receiver’s minimum latency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinLatency")]
    public int? MinLatency { get; init; }

    /// <summary>
    /// The protocol that is used by the source or output. Elemental MediaConnect no longer supports the Fujitsu QoS protocol. This reference is maintained for legacy purposes only.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public required ProtocolTransport Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The remote ID for the Zixi-pull stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteId")]
    public string? RemoteId { get; init; }

    /// <summary>
    /// The port that the flow uses to send outbound requests to initiate connection with the sender.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SenderControlPort")]
    public int? SenderControlPort { get; init; }

    /// <summary>
    /// The IP address that the flow communicates with to initiate connection with the sender.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SenderIpAddress")]
    public string? SenderIpAddress { get; init; }

    /// <summary>
    /// The smoothing latency in milliseconds for RIST, RTP, and RTP-FEC streams.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SmoothingLatency")]
    public int? SmoothingLatency { get; init; }

    /// <summary>
    /// Source IP or domain name for SRT-caller protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceListenerAddress")]
    public string? SourceListenerAddress { get; init; }

    /// <summary>
    /// Source port for SRT-caller protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceListenerPort")]
    public int? SourceListenerPort { get; init; }

    /// <summary>
    /// The stream ID that you want to use for this transport. This parameter applies only to Zixi and SRT caller-based streams.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamId")]
    public string? StreamId { get; init; }

    /// <summary>
    /// A quality setting for the NDI Speed HQ encoder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiSpeedHqQuality")]
    public int? NdiSpeedHqQuality { get; init; }

    /// <summary>
    /// A suffix for the name of the NDI® sender that the flow creates. If a custom name isn't specified, MediaConnect uses the output name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiProgramName")]
    public string? NdiProgramName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiSourceSettings")]
    public NdiSourceSettings? NdiSourceSettings { get; init; }

    /// <summary>
    /// The timecode source for NDI output frames. For NDI outputs, this field is always present and defaults to EMBEDDED_TIMECODE. EMBEDDED_TIMECODE - Preserves timecodes from the input transport stream. The timecodes must be embedded in the video stream as SEI timing messages. If no embedded timecode is detected, MediaConnect uses the UTC system time instead. UTC_SYSTEM_TIME - Generates timecodes based on the system clock time when each frame is sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiOutputTimecodeSource")]
    public NdiOutputTimecodeSource? NdiOutputTimecodeSource { get; init; }

    /// <summary>
    /// The audio reference level of the NDI receiver, in decibels relative to full scale (dBFS). Common values are -20 (NDI and SMPTE) and -18 (EBU). For NDI outputs, this field is always present and defaults to -20.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiAudioReferenceLevel")]
    public int? NdiAudioReferenceLevel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransportAwsMediaConnectOutputsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CidrAllowList.ValueEquals(other.CidrAllowList)
            && MaxBitrate.ValueEquals(other.MaxBitrate)
            && MaxLatency.ValueEquals(other.MaxLatency)
            && MaxSyncBuffer.ValueEquals(other.MaxSyncBuffer)
            && MinLatency.ValueEquals(other.MinLatency)
            && Protocol.ValueEquals(other.Protocol)
            && RemoteId.ValueEquals(other.RemoteId)
            && SenderControlPort.ValueEquals(other.SenderControlPort)
            && SenderIpAddress.ValueEquals(other.SenderIpAddress)
            && SmoothingLatency.ValueEquals(other.SmoothingLatency)
            && SourceListenerAddress.ValueEquals(other.SourceListenerAddress)
            && SourceListenerPort.ValueEquals(other.SourceListenerPort)
            && StreamId.ValueEquals(other.StreamId)
            && NdiSpeedHqQuality.ValueEquals(other.NdiSpeedHqQuality)
            && NdiProgramName.ValueEquals(other.NdiProgramName)
            && NdiSourceSettings.ValueEquals(other.NdiSourceSettings)
            && NdiOutputTimecodeSource.ValueEquals(other.NdiOutputTimecodeSource)
            && NdiAudioReferenceLevel.ValueEquals(other.NdiAudioReferenceLevel)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CidrAllowList);
        hash.AddValue(MaxBitrate);
        hash.AddValue(MaxLatency);
        hash.AddValue(MaxSyncBuffer);
        hash.AddValue(MinLatency);
        hash.AddValue(Protocol);
        hash.AddValue(RemoteId);
        hash.AddValue(SenderControlPort);
        hash.AddValue(SenderIpAddress);
        hash.AddValue(SmoothingLatency);
        hash.AddValue(SourceListenerAddress);
        hash.AddValue(SourceListenerPort);
        hash.AddValue(StreamId);
        hash.AddValue(NdiSpeedHqQuality);
        hash.AddValue(NdiProgramName);
        hash.AddValue(NdiSourceSettings);
        hash.AddValue(NdiOutputTimecodeSource);
        hash.AddValue(NdiAudioReferenceLevel);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
