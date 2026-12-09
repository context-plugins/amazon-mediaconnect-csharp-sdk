using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record V1FlowsSourceRequestUpdateFlowSource
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Decryption")]
    public UpdateEncryption? Decryption { get; init; }

    /// <summary>
    /// A description of the source. This description is not visible outside of the current Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the entitlement that allows you to subscribe to the flow. The entitlement is set by the content originator, and the ARN is generated as part of the originator's flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntitlementArn")]
    public string? EntitlementArn { get; init; }

    /// <summary>
    /// The port that the flow listens on for incoming content. If the protocol of the source is Zixi, the port must be set to 2088.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngestPort")]
    public int? IngestPort { get; init; }

    /// <summary>
    /// The maximum bitrate for RIST, RTP, and RTP-FEC streams.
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
    /// The media stream that is associated with the source, and the parameters for that association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaStreamSourceConfigurations")]
    public IReadOnlyList<MediaStreamSourceConfigurationRequest>? MediaStreamSourceConfigurations { get; init; }

    /// <summary>
    /// The minimum latency in milliseconds for SRT-based streams. In streams that use the SRT protocol, this value that you set on your MediaConnect source or output represents the minimal potential latency of that connection. The latency of the stream is set to the highest number between the sender’s minimum latency and the receiver’s minimum latency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinLatency")]
    public int? MinLatency { get; init; }

    /// <summary>
    /// The protocol that the source uses to deliver the content to MediaConnect. Elemental MediaConnect no longer supports the Fujitsu QoS protocol. This reference is maintained for legacy purposes only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public ProtocolV1FlowsSourceRequest? Protocol { get; init; }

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
    /// The source IP or domain name for SRT-caller protocol.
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
    /// The name of the VPC interface that you want to send your output to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcInterfaceName")]
    public string? VpcInterfaceName { get; init; }

    /// <summary>
    /// The range of IP addresses that are allowed to contribute content to your source. Format the IP addresses as a Classless Inter-Domain Routing (CIDR) block; for example, 10.0.0.0/16.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WhitelistCidr")]
    public string? WhitelistCidr { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayBridgeSource")]
    public UpdateGatewayBridgeSourceRequest? GatewayBridgeSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiSourceSettings")]
    public NdiSourceSettings? NdiSourceSettings { get; init; }

    /// <summary>
    /// Indicates whether to enable or disable router integration for this flow source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterIntegrationState")]
    public RouterIntegrationStateV1FlowsSourceRequest? RouterIntegrationState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterIntegrationTransitDecryption")]
    public FlowTransitEncryption? RouterIntegrationTransitDecryption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1FlowsSourceRequestUpdateFlowSource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Decryption.ValueEquals(other.Decryption)
            && Description.ValueEquals(other.Description)
            && EntitlementArn.ValueEquals(other.EntitlementArn)
            && IngestPort.ValueEquals(other.IngestPort)
            && MaxBitrate.ValueEquals(other.MaxBitrate)
            && MaxLatency.ValueEquals(other.MaxLatency)
            && MaxSyncBuffer.ValueEquals(other.MaxSyncBuffer)
            && MediaStreamSourceConfigurations.ValueEquals(other.MediaStreamSourceConfigurations)
            && MinLatency.ValueEquals(other.MinLatency)
            && Protocol.ValueEquals(other.Protocol)
            && SenderControlPort.ValueEquals(other.SenderControlPort)
            && SenderIpAddress.ValueEquals(other.SenderIpAddress)
            && SourceListenerAddress.ValueEquals(other.SourceListenerAddress)
            && SourceListenerPort.ValueEquals(other.SourceListenerPort)
            && StreamId.ValueEquals(other.StreamId)
            && VpcInterfaceName.ValueEquals(other.VpcInterfaceName)
            && WhitelistCidr.ValueEquals(other.WhitelistCidr)
            && GatewayBridgeSource.ValueEquals(other.GatewayBridgeSource)
            && NdiSourceSettings.ValueEquals(other.NdiSourceSettings)
            && RouterIntegrationState.ValueEquals(other.RouterIntegrationState)
            && RouterIntegrationTransitDecryption.ValueEquals(other.RouterIntegrationTransitDecryption)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Decryption);
        hash.AddValue(Description);
        hash.AddValue(EntitlementArn);
        hash.AddValue(IngestPort);
        hash.AddValue(MaxBitrate);
        hash.AddValue(MaxLatency);
        hash.AddValue(MaxSyncBuffer);
        hash.AddValue(MediaStreamSourceConfigurations);
        hash.AddValue(MinLatency);
        hash.AddValue(Protocol);
        hash.AddValue(SenderControlPort);
        hash.AddValue(SenderIpAddress);
        hash.AddValue(SourceListenerAddress);
        hash.AddValue(SourceListenerPort);
        hash.AddValue(StreamId);
        hash.AddValue(VpcInterfaceName);
        hash.AddValue(WhitelistCidr);
        hash.AddValue(GatewayBridgeSource);
        hash.AddValue(NdiSourceSettings);
        hash.AddValue(RouterIntegrationState);
        hash.AddValue(RouterIntegrationTransitDecryption);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
