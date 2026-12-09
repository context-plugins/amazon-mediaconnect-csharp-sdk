using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record Output
{
    /// <summary>
    /// Percentage from 0-100 of the data transfer cost to be billed to the subscriber.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataTransferSubscriberFeePercent")]
    public int? DataTransferSubscriberFeePercent { get; init; }

    /// <summary>
    /// A description of the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The address where you want to send the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public string? Destination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encryption")]
    public Encryption? Encryption { get; init; }

    /// <summary>
    /// The ARN of the entitlement on the originator''s flow. This value is relevant only on entitled flows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntitlementArn")]
    public string? EntitlementArn { get; init; }

    /// <summary>
    /// The IP address that the receiver requires in order to establish a connection with the flow. For public networking, the ListenerAddress is represented by the elastic IP address of the flow. For private networking, the ListenerAddress is represented by the elastic network interface IP address of the VPC. This field applies only to outputs that use the Zixi pull or SRT listener protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListenerAddress")]
    public string? ListenerAddress { get; init; }

    /// <summary>
    /// The input ARN of the MediaLive channel. This parameter is relevant only for outputs that were added by creating a MediaLive input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaLiveInputArn")]
    public string? MediaLiveInputArn { get; init; }

    /// <summary>
    /// The configuration for each media stream that is associated with the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaStreamOutputConfigurations")]
    public IReadOnlyList<MediaStreamOutputConfiguration>? MediaStreamOutputConfigurations { get; init; }

    /// <summary>
    /// The name of the output. This value must be unique within the current flow.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the output.
    /// </summary>
    [JsonPropertyName("OutputArn")]
    public required string OutputArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port to use when content is distributed to this output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Transport")]
    public Transport? Transport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcInterfaceAttachment")]
    public VpcInterfaceAttachment? VpcInterfaceAttachment { get; init; }

    /// <summary>
    /// The ARN of the bridge added to this output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BridgeArn")]
    public string? BridgeArn { get; init; }

    /// <summary>
    /// The bridge output ports currently in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BridgePorts")]
    public IReadOnlyList<int>? BridgePorts { get; init; }

    /// <summary>
    /// An indication of whether the output is transmitting data or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputStatus")]
    public OutputStatus? OutputStatus { get; init; }

    /// <summary>
    /// The IP address of the device that is currently receiving content from this output. For outputs that use protocols where you specify the destination (such as SRT Caller or Zixi Push), this value matches the configured destination address. For outputs that use listener protocols (such as SRT Listener), this value shows the address of the connected receiver. Peer IP addresses aren't available for entitlements, managed MediaLive outputs, NDI® sources and outputs, and CDI/ST2110 outputs. The peer IP address might not be visible for flows that haven't been started yet, or flows that were started bef
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerIpAddress")]
    public string? PeerIpAddress { get; init; }

    /// <summary>
    /// Indicates if router integration is enabled or disabled on the flow output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterIntegrationState")]
    public RouterIntegrationState? RouterIntegrationState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterIntegrationTransitEncryption")]
    public FlowTransitEncryption? RouterIntegrationTransitEncryption { get; init; }

    /// <summary>
    /// The ARN of the router input that's connected to this flow output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedRouterInputArn")]
    public string? ConnectedRouterInputArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Output? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataTransferSubscriberFeePercent.ValueEquals(other.DataTransferSubscriberFeePercent)
            && Description.ValueEquals(other.Description)
            && Destination.ValueEquals(other.Destination)
            && Encryption.ValueEquals(other.Encryption)
            && EntitlementArn.ValueEquals(other.EntitlementArn)
            && ListenerAddress.ValueEquals(other.ListenerAddress)
            && MediaLiveInputArn.ValueEquals(other.MediaLiveInputArn)
            && MediaStreamOutputConfigurations.ValueEquals(other.MediaStreamOutputConfigurations)
            && Name.ValueEquals(other.Name)
            && OutputArn.ValueEquals(other.OutputArn)
            && Port.ValueEquals(other.Port)
            && Transport.ValueEquals(other.Transport)
            && VpcInterfaceAttachment.ValueEquals(other.VpcInterfaceAttachment)
            && BridgeArn.ValueEquals(other.BridgeArn)
            && BridgePorts.ValueEquals(other.BridgePorts)
            && OutputStatus.ValueEquals(other.OutputStatus)
            && PeerIpAddress.ValueEquals(other.PeerIpAddress)
            && RouterIntegrationState.ValueEquals(other.RouterIntegrationState)
            && RouterIntegrationTransitEncryption.ValueEquals(other.RouterIntegrationTransitEncryption)
            && ConnectedRouterInputArn.ValueEquals(other.ConnectedRouterInputArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataTransferSubscriberFeePercent);
        hash.AddValue(Description);
        hash.AddValue(Destination);
        hash.AddValue(Encryption);
        hash.AddValue(EntitlementArn);
        hash.AddValue(ListenerAddress);
        hash.AddValue(MediaLiveInputArn);
        hash.AddValue(MediaStreamOutputConfigurations);
        hash.AddValue(Name);
        hash.AddValue(OutputArn);
        hash.AddValue(Port);
        hash.AddValue(Transport);
        hash.AddValue(VpcInterfaceAttachment);
        hash.AddValue(BridgeArn);
        hash.AddValue(BridgePorts);
        hash.AddValue(OutputStatus);
        hash.AddValue(PeerIpAddress);
        hash.AddValue(RouterIntegrationState);
        hash.AddValue(RouterIntegrationTransitEncryption);
        hash.AddValue(ConnectedRouterInputArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
