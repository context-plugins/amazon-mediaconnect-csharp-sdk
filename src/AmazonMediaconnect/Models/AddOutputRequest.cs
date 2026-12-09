using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record AddOutputRequest
{
    /// <summary>
    /// The range of IP addresses that should be allowed to initiate output requests to this flow. These IP addresses should be in the form of a Classless Inter-Domain Routing (CIDR) block; for example, 10.0.0.0/16.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrAllowList")]
    public IReadOnlyList<string>? CidrAllowList { get; init; }

    /// <summary>
    /// A description of the output. This description appears only on the Audit Manager console and will not be seen by the end user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The IP address from which video will be sent to output destinations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public string? Destination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encryption")]
    public Encryption? Encryption { get; init; }

    /// <summary>
    /// The maximum latency in milliseconds. This parameter applies only to RIST-based and Zixi-based streams.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxLatency")]
    public int? MaxLatency { get; init; }

    /// <summary>
    /// The media streams that are associated with the output, and the parameters for those associations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaStreamOutputConfigurations")]
    public IReadOnlyList<MediaStreamOutputConfigurationRequest>? MediaStreamOutputConfigurations { get; init; }

    /// <summary>
    /// The minimum latency in milliseconds for SRT-based streams. In streams that use the SRT protocol, this value that you set on your MediaConnect source or output represents the minimal potential latency of that connection. The latency of the stream is set to the highest number between the sender’s minimum latency and the receiver’s minimum latency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinLatency")]
    public int? MinLatency { get; init; }

    /// <summary>
    /// The name of the output. This value must be unique within the current flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The port to use when content is distributed to this output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The protocol to use for the output. Elemental MediaConnect no longer supports the Fujitsu QoS protocol. This reference is maintained for legacy purposes only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public ProtocolVariantJazrpb? Protocol { get; init; }

    /// <summary>
    /// The remote ID for the Zixi-pull output stream.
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
    /// The smoothing latency in milliseconds for RIST, RTP, and RTP-FEC streams.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SmoothingLatency")]
    public int? SmoothingLatency { get; init; }

    /// <summary>
    /// The stream ID that you want to use for this transport. This parameter applies only to Zixi and SRT caller-based streams.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamId")]
    public string? StreamId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcInterfaceAttachment")]
    public VpcInterfaceAttachment? VpcInterfaceAttachment { get; init; }

    /// <summary>
    /// An indication of whether the new output should be enabled or disabled as soon as it is created. If you don't specify the outputStatus field in your request, MediaConnect sets it to ENABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputStatus")]
    public OutputStatusAddOutputRequest? OutputStatus { get; init; }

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

    /// <summary>
    /// The key-value pairs that can be used to tag and organize the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputTags")]
    public IReadOnlyDictionary<string, string>? OutputTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Indicates whether to enable or disable router integration when creating a new flow output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterIntegrationState")]
    public RouterIntegrationStateAddOutputRequest? RouterIntegrationState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterIntegrationTransitEncryption")]
    public FlowTransitEncryption? RouterIntegrationTransitEncryption { get; init; }

    /// <summary>
    /// Controls how MediaConnect generates timecodes for NDI output frames. If you don't specify this field, MediaConnect uses EMBEDDED_TIMECODE. EMBEDDED_TIMECODE (default) - Preserves timecodes from the input transport stream. The timecodes must be embedded in the video stream as SEI timing messages. If no embedded timecode is detected, MediaConnect uses the UTC system time instead. UTC_SYSTEM_TIME - Generates timecodes based on the system clock time when each frame is sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiOutputTimecodeSource")]
    public NdiOutputTimecodeSourceAddOutputRequest? NdiOutputTimecodeSource { get; init; }

    /// <summary>
    /// The audio reference level of the NDI receiver, in decibels relative to full scale (dBFS). Common values are -20 (NDI and SMPTE) and -18 (EBU). If you don't specify this field, MediaConnect uses -20.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiAudioReferenceLevel")]
    public int? NdiAudioReferenceLevel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddOutputRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CidrAllowList.ValueEquals(other.CidrAllowList)
            && Description.ValueEquals(other.Description)
            && Destination.ValueEquals(other.Destination)
            && Encryption.ValueEquals(other.Encryption)
            && MaxLatency.ValueEquals(other.MaxLatency)
            && MediaStreamOutputConfigurations.ValueEquals(other.MediaStreamOutputConfigurations)
            && MinLatency.ValueEquals(other.MinLatency)
            && Name.ValueEquals(other.Name)
            && Port.ValueEquals(other.Port)
            && Protocol.ValueEquals(other.Protocol)
            && RemoteId.ValueEquals(other.RemoteId)
            && SenderControlPort.ValueEquals(other.SenderControlPort)
            && SmoothingLatency.ValueEquals(other.SmoothingLatency)
            && StreamId.ValueEquals(other.StreamId)
            && VpcInterfaceAttachment.ValueEquals(other.VpcInterfaceAttachment)
            && OutputStatus.ValueEquals(other.OutputStatus)
            && NdiSpeedHqQuality.ValueEquals(other.NdiSpeedHqQuality)
            && NdiProgramName.ValueEquals(other.NdiProgramName)
            && OutputTags.ValueEquals(other.OutputTags)
            && RouterIntegrationState.ValueEquals(other.RouterIntegrationState)
            && RouterIntegrationTransitEncryption.ValueEquals(other.RouterIntegrationTransitEncryption)
            && NdiOutputTimecodeSource.ValueEquals(other.NdiOutputTimecodeSource)
            && NdiAudioReferenceLevel.ValueEquals(other.NdiAudioReferenceLevel)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CidrAllowList);
        hash.AddValue(Description);
        hash.AddValue(Destination);
        hash.AddValue(Encryption);
        hash.AddValue(MaxLatency);
        hash.AddValue(MediaStreamOutputConfigurations);
        hash.AddValue(MinLatency);
        hash.AddValue(Name);
        hash.AddValue(Port);
        hash.AddValue(Protocol);
        hash.AddValue(RemoteId);
        hash.AddValue(SenderControlPort);
        hash.AddValue(SmoothingLatency);
        hash.AddValue(StreamId);
        hash.AddValue(VpcInterfaceAttachment);
        hash.AddValue(OutputStatus);
        hash.AddValue(NdiSpeedHqQuality);
        hash.AddValue(NdiProgramName);
        hash.AddValue(OutputTags);
        hash.AddValue(RouterIntegrationState);
        hash.AddValue(RouterIntegrationTransitEncryption);
        hash.AddValue(NdiOutputTimecodeSource);
        hash.AddValue(NdiAudioReferenceLevel);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
