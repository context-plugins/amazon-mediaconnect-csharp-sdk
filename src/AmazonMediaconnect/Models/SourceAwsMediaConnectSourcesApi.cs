using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record SourceAwsMediaConnectSourcesApi
{
    /// <summary>
    /// Percentage from 0-100 of the data transfer cost to be billed to the subscriber.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataTransferSubscriberFeePercent")]
    public int? DataTransferSubscriberFeePercent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Decryption")]
    public Encryption? Decryption { get; init; }

    /// <summary>
    /// A description for the source. This value is not used or seen outside of the current MediaConnect account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ARN of the entitlement that allows you to subscribe to content that comes from another Amazon Web Services account. The entitlement is set by the content originator and the ARN is generated as part of the originator's flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntitlementArn")]
    public string? EntitlementArn { get; init; }

    /// <summary>
    /// The IP address that the flow will be listening on for incoming content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngestIp")]
    public string? IngestIp { get; init; }

    /// <summary>
    /// The port that the flow will be listening on for incoming content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngestPort")]
    public int? IngestPort { get; init; }

    /// <summary>
    /// The media streams that are associated with the source, and the parameters for those associations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaStreamSourceConfigurations")]
    public IReadOnlyList<MediaStreamSourceConfiguration>? MediaStreamSourceConfigurations { get; init; }

    /// <summary>
    /// The name of the source.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The ARN of the source.
    /// </summary>
    [JsonPropertyName("SourceArn")]
    public required string SourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Transport")]
    public TransportAwsMediaConnectOutputsApi? Transport { get; init; }

    /// <summary>
    /// The name of the VPC interface that is used for this source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcInterfaceName")]
    public string? VpcInterfaceName { get; init; }

    /// <summary>
    /// The range of IP addresses that should be allowed to contribute content to your source. These IP addresses should be in the form of a Classless Inter-Domain Routing (CIDR) block; for example, 10.0.0.0/16.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WhitelistCidr")]
    public string? WhitelistCidr { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayBridgeSource")]
    public GatewayBridgeSource? GatewayBridgeSource { get; init; }

    /// <summary>
    /// The IP address of the device that is currently sending content to this source. For sources that use protocols where you specify the origin (such as SRT Caller), this value matches the configured origin address. For sources that use listener protocols (such as SRT Listener or RTP), this value shows the address of the connected sender. Peer IP addresses aren't available for entitlements and CDI/ST2110 sources. The peer IP address might not be visible for flows that haven't been started yet, or flows that were started before May 2025. In these cases, restart your flow to see the peer IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerIpAddress")]
    public string? PeerIpAddress { get; init; }

    /// <summary>
    /// Indicates if router integration is enabled or disabled on the flow source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterIntegrationState")]
    public RouterIntegrationStateSource? RouterIntegrationState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouterIntegrationTransitDecryption")]
    public FlowTransitEncryption? RouterIntegrationTransitDecryption { get; init; }

    /// <summary>
    /// The ARN of the router output that's currently connected to this source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedRouterOutputArn")]
    public string? ConnectedRouterOutputArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SourceAwsMediaConnectSourcesApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataTransferSubscriberFeePercent.ValueEquals(other.DataTransferSubscriberFeePercent)
            && Decryption.ValueEquals(other.Decryption)
            && Description.ValueEquals(other.Description)
            && EntitlementArn.ValueEquals(other.EntitlementArn)
            && IngestIp.ValueEquals(other.IngestIp)
            && IngestPort.ValueEquals(other.IngestPort)
            && MediaStreamSourceConfigurations.ValueEquals(other.MediaStreamSourceConfigurations)
            && Name.ValueEquals(other.Name)
            && SenderControlPort.ValueEquals(other.SenderControlPort)
            && SenderIpAddress.ValueEquals(other.SenderIpAddress)
            && SourceArn.ValueEquals(other.SourceArn)
            && Transport.ValueEquals(other.Transport)
            && VpcInterfaceName.ValueEquals(other.VpcInterfaceName)
            && WhitelistCidr.ValueEquals(other.WhitelistCidr)
            && GatewayBridgeSource.ValueEquals(other.GatewayBridgeSource)
            && PeerIpAddress.ValueEquals(other.PeerIpAddress)
            && RouterIntegrationState.ValueEquals(other.RouterIntegrationState)
            && RouterIntegrationTransitDecryption.ValueEquals(other.RouterIntegrationTransitDecryption)
            && ConnectedRouterOutputArn.ValueEquals(other.ConnectedRouterOutputArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataTransferSubscriberFeePercent);
        hash.AddValue(Decryption);
        hash.AddValue(Description);
        hash.AddValue(EntitlementArn);
        hash.AddValue(IngestIp);
        hash.AddValue(IngestPort);
        hash.AddValue(MediaStreamSourceConfigurations);
        hash.AddValue(Name);
        hash.AddValue(SenderControlPort);
        hash.AddValue(SenderIpAddress);
        hash.AddValue(SourceArn);
        hash.AddValue(Transport);
        hash.AddValue(VpcInterfaceName);
        hash.AddValue(WhitelistCidr);
        hash.AddValue(GatewayBridgeSource);
        hash.AddValue(PeerIpAddress);
        hash.AddValue(RouterIntegrationState);
        hash.AddValue(RouterIntegrationTransitDecryption);
        hash.AddValue(ConnectedRouterOutputArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
