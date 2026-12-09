using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record Flow
{
    /// <summary>
    /// The Availability Zone that you want to create the flow in. These options are limited to the Availability Zones within the current Amazon Web Services Region.
    /// </summary>
    [JsonPropertyName("AvailabilityZone")]
    public required string AvailabilityZone
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the flow. This value is not used or seen outside of the current MediaConnect account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The IP address from which video will be sent to output destinations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressIp")]
    public string? EgressIp { get; init; }

    /// <summary>
    /// The entitlements in this flow.
    /// </summary>
    [JsonPropertyName("Entitlements")]
    public required IReadOnlyList<Entitlement> Entitlements
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow.
    /// </summary>
    [JsonPropertyName("FlowArn")]
    public required string FlowArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The media streams that are associated with the flow. After you associate a media stream with a source, you can also associate it with outputs on the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaStreams")]
    public IReadOnlyList<MediaStream>? MediaStreams { get; init; }

    /// <summary>
    /// The name of the flow.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The outputs in this flow.
    /// </summary>
    [JsonPropertyName("Outputs")]
    public required IReadOnlyList<Output> Outputs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Source")]
    public required Source Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceFailoverConfig")]
    public FailoverConfigAwsMediaConnectFlowsApi? SourceFailoverConfig { get; init; }

    /// <summary>
    /// The settings for the sources that are assigned to the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sources")]
    public IReadOnlyList<Source>? Sources { get; init; }

    /// <summary>
    /// The current status of the flow.
    /// </summary>
    [JsonPropertyName("Status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The VPC Interfaces for this flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcInterfaces")]
    public IReadOnlyList<VpcInterface>? VpcInterfaces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Maintenance")]
    public Maintenance? Maintenance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceMonitoringConfig")]
    public MonitoringConfig? SourceMonitoringConfig { get; init; }

    /// <summary>
    /// Determines the processing capacity and feature set of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowSize")]
    public FlowSize? FlowSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiConfig")]
    public NdiConfig? NdiConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncodingConfig")]
    public EncodingConfig? EncodingConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Flow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && Description.ValueEquals(other.Description)
            && EgressIp.ValueEquals(other.EgressIp)
            && Entitlements.ValueEquals(other.Entitlements)
            && FlowArn.ValueEquals(other.FlowArn)
            && MediaStreams.ValueEquals(other.MediaStreams)
            && Name.ValueEquals(other.Name)
            && Outputs.ValueEquals(other.Outputs)
            && Source.ValueEquals(other.Source)
            && SourceFailoverConfig.ValueEquals(other.SourceFailoverConfig)
            && Sources.ValueEquals(other.Sources)
            && Status.ValueEquals(other.Status)
            && VpcInterfaces.ValueEquals(other.VpcInterfaces)
            && Maintenance.ValueEquals(other.Maintenance)
            && SourceMonitoringConfig.ValueEquals(other.SourceMonitoringConfig)
            && FlowSize.ValueEquals(other.FlowSize)
            && NdiConfig.ValueEquals(other.NdiConfig)
            && EncodingConfig.ValueEquals(other.EncodingConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(Description);
        hash.AddValue(EgressIp);
        hash.AddValue(Entitlements);
        hash.AddValue(FlowArn);
        hash.AddValue(MediaStreams);
        hash.AddValue(Name);
        hash.AddValue(Outputs);
        hash.AddValue(Source);
        hash.AddValue(SourceFailoverConfig);
        hash.AddValue(Sources);
        hash.AddValue(Status);
        hash.AddValue(VpcInterfaces);
        hash.AddValue(Maintenance);
        hash.AddValue(SourceMonitoringConfig);
        hash.AddValue(FlowSize);
        hash.AddValue(NdiConfig);
        hash.AddValue(EncodingConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
