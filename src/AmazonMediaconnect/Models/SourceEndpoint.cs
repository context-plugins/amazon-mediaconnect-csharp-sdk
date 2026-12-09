using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record SourceEndpoint
{
    /// <summary>
    /// The name of the source endpoint.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the source endpoint.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the source endpoint.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the source endpoint.
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Amazon Web Services Region in which the source endpoint is located.
    /// </summary>
    [JsonPropertyName("RegionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Availability Zone in which the source endpoint is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The ID of the Availability Zone in which the source endpoint is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The date and time when the source endpoint was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the source endpoint was last updated.
    /// </summary>
    [JsonPropertyName("UpdatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The entity that manages the lifecycle of the source endpoint.
    /// </summary>
    [JsonPropertyName("LifecycleManagement")]
    public required LifecycleManagementAwsMediaConnectOperationsApi LifecycleManagement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status messages for the source endpoint.
    /// </summary>
    [JsonPropertyName("Messages")]
    public required IReadOnlyList<SourceEndpointMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the source endpoint. Valid values include the following: STANDARD – A source endpoint that represents an external source over a standard protocol, such as RTP, RIST, or SRT. ROUTER_OUTPUT – A source endpoint that represents a router output.
    /// </summary>
    [JsonPropertyName("SourceType")]
    public required SourceTypeAwsMediaConnectOperationsApi SourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("Configuration")]
    public required SourceEndpointConfiguration Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether this account owns the source endpoint or consumes it from another account through RAM.
    /// </summary>
    [JsonPropertyName("ResourceShareOwnership")]
    public required ResourceShareOwnershipAwsMediaConnectOperationsApi ResourceShareOwnership
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("ResourceShareDetails")]
    public required ResourceShareDetails ResourceShareDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The registration state of the source endpoint. Valid values include the following: REGISTERED – The source endpoint is registered and ready to use. REGISTERING – MediaConnect is registering the source endpoint. DEREGISTERING – MediaConnect is deregistering the source endpoint. REGISTRATION_FAILED – MediaConnect couldn't register the source endpoint.
    /// </summary>
    [JsonPropertyName("RegistrationState")]
    public required RegistrationStateAwsMediaConnectOperationsApi RegistrationState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The connection state of the source endpoint. Valid values include the following: CONNECTED – The source endpoint is connected to a destination endpoint. DISCONNECTED – The source endpoint isn't connected to a destination endpoint. CONNECTING – The source endpoint is connecting to a destination endpoint. DISCONNECTING – The source endpoint is disconnecting from a destination endpoint.
    /// </summary>
    [JsonPropertyName("ConnectionState")]
    public required ConnectionStateAwsMediaConnectOperationsApi ConnectionState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionDetails")]
    public SourceEndpointConnectionDetails? ConnectionDetails { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the destination endpoints that are connected to the source endpoint.
    /// </summary>
    [JsonPropertyName("ConnectedDestinations")]
    public required IReadOnlyList<string> ConnectedDestinations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of encryption used for the source endpoint connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionType")]
    public EncryptionTypeSecretsmanager? EncryptionType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionConfiguration")]
    public EndpointEncryptionConfiguration? EncryptionConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("AssociatedResourceDetails")]
    public required SourceEndpointAssociatedResourceDetails AssociatedResourceDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags associated with the source endpoint. Each tag is a key-value pair.
    /// </summary>
    [JsonPropertyName("Tags")]
    public required IReadOnlyDictionary<string, string> Tags
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SourceEndpoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && Description.ValueEquals(other.Description)
            && RegionName.ValueEquals(other.RegionName)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && LifecycleManagement.ValueEquals(other.LifecycleManagement)
            && Messages.ValueEquals(other.Messages)
            && SourceType.ValueEquals(other.SourceType)
            && Configuration.ValueEquals(other.Configuration)
            && ResourceShareOwnership.ValueEquals(other.ResourceShareOwnership)
            && ResourceShareDetails.ValueEquals(other.ResourceShareDetails)
            && RegistrationState.ValueEquals(other.RegistrationState)
            && ConnectionState.ValueEquals(other.ConnectionState)
            && ConnectionDetails.ValueEquals(other.ConnectionDetails)
            && ConnectedDestinations.ValueEquals(other.ConnectedDestinations)
            && EncryptionType.ValueEquals(other.EncryptionType)
            && EncryptionConfiguration.ValueEquals(other.EncryptionConfiguration)
            && AssociatedResourceDetails.ValueEquals(other.AssociatedResourceDetails)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(Description);
        hash.AddValue(RegionName);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(LifecycleManagement);
        hash.AddValue(Messages);
        hash.AddValue(SourceType);
        hash.AddValue(Configuration);
        hash.AddValue(ResourceShareOwnership);
        hash.AddValue(ResourceShareDetails);
        hash.AddValue(RegistrationState);
        hash.AddValue(ConnectionState);
        hash.AddValue(ConnectionDetails);
        hash.AddValue(ConnectedDestinations);
        hash.AddValue(EncryptionType);
        hash.AddValue(EncryptionConfiguration);
        hash.AddValue(AssociatedResourceDetails);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
