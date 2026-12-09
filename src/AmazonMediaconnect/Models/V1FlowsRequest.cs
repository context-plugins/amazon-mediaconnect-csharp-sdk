using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record V1FlowsRequest
{
    /// <summary>
    /// The Availability Zone that you want to create the flow in. These options are limited to the Availability Zones within the current Amazon Web Services Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The entitlements that you want to grant on a flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Entitlements")]
    public IReadOnlyList<GrantEntitlementRequest>? Entitlements { get; init; }

    /// <summary>
    /// The media streams that you want to add to the flow. You can associate these media streams with sources and outputs on the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaStreams")]
    public IReadOnlyList<AddMediaStreamRequest>? MediaStreams { get; init; }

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
    /// The outputs that you want to add to this flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Outputs")]
    public IReadOnlyList<AddOutputRequest>? Outputs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public SetSourceRequest? Source { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceFailoverConfig")]
    public FailoverConfigAwsMediaConnectFlowsApi? SourceFailoverConfig { get; init; }

    /// <summary>
    /// The sources that are assigned to the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sources")]
    public IReadOnlyList<SetSourceRequest>? Sources { get; init; }

    /// <summary>
    /// The VPC interfaces you want on the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcInterfaces")]
    public IReadOnlyList<VpcInterfaceRequest>? VpcInterfaces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Maintenance")]
    public AddMaintenance? Maintenance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceMonitoringConfig")]
    public MonitoringConfig? SourceMonitoringConfig { get; init; }

    /// <summary>
    /// Determines the processing capacity and feature set of the flow. Set this optional parameter to LARGE if you want to enable NDI sources or outputs on the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowSize")]
    public FlowSizeV1FlowsRequest? FlowSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NdiConfig")]
    public NdiConfig? NdiConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncodingConfig")]
    public EncodingConfig? EncodingConfig { get; init; }

    /// <summary>
    /// The key-value pairs that can be used to tag and organize the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowTags")]
    public IReadOnlyDictionary<string, string>? FlowTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1FlowsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && Entitlements.ValueEquals(other.Entitlements)
            && MediaStreams.ValueEquals(other.MediaStreams)
            && Name.ValueEquals(other.Name)
            && Outputs.ValueEquals(other.Outputs)
            && Source.ValueEquals(other.Source)
            && SourceFailoverConfig.ValueEquals(other.SourceFailoverConfig)
            && Sources.ValueEquals(other.Sources)
            && VpcInterfaces.ValueEquals(other.VpcInterfaces)
            && Maintenance.ValueEquals(other.Maintenance)
            && SourceMonitoringConfig.ValueEquals(other.SourceMonitoringConfig)
            && FlowSize.ValueEquals(other.FlowSize)
            && NdiConfig.ValueEquals(other.NdiConfig)
            && EncodingConfig.ValueEquals(other.EncodingConfig)
            && FlowTags.ValueEquals(other.FlowTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(Entitlements);
        hash.AddValue(MediaStreams);
        hash.AddValue(Name);
        hash.AddValue(Outputs);
        hash.AddValue(Source);
        hash.AddValue(SourceFailoverConfig);
        hash.AddValue(Sources);
        hash.AddValue(VpcInterfaces);
        hash.AddValue(Maintenance);
        hash.AddValue(SourceMonitoringConfig);
        hash.AddValue(FlowSize);
        hash.AddValue(NdiConfig);
        hash.AddValue(EncodingConfig);
        hash.AddValue(FlowTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
