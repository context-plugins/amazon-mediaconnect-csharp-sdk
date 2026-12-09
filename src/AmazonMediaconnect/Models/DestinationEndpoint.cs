using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record DestinationEndpoint
{
    /// <summary>
    /// The name of the destination endpoint.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the destination endpoint.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the destination endpoint.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the destination endpoint.
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Amazon Web Services Region in which the destination endpoint is located.
    /// </summary>
    [JsonPropertyName("RegionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Availability Zone in which the destination endpoint is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The ID of the Availability Zone in which the destination endpoint is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The date and time when the destination endpoint was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the destination endpoint was last updated.
    /// </summary>
    [JsonPropertyName("UpdatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The entity that manages the lifecycle of the destination endpoint.
    /// </summary>
    [JsonPropertyName("LifecycleManagement")]
    public required LifecycleManagement LifecycleManagement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status messages for the destination endpoint.
    /// </summary>
    [JsonPropertyName("Messages")]
    public required IReadOnlyList<DestinationEndpointMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the destination endpoint. Valid values include the following: STANDARD – A destination endpoint that represents an external destination over a standard protocol, such as RTP, RIST, or SRT. ROUTER_INPUT – A destination endpoint that represents a router input.
    /// </summary>
    [JsonPropertyName("DestinationType")]
    public required DestinationType DestinationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("Configuration")]
    public required DestinationEndpointConfiguration Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether this account owns the destination endpoint or consumes it from another account through RAM.
    /// </summary>
    [JsonPropertyName("ResourceShareOwnership")]
    public required ResourceShareOwnership ResourceShareOwnership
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
    /// The registration state of the destination endpoint. Valid values include the following: REGISTERED – The destination endpoint is registered and ready to use. REGISTERING – MediaConnect is registering the destination endpoint. DEREGISTERING – MediaConnect is deregistering the destination endpoint. REGISTRATION_FAILED – MediaConnect couldn't register the destination endpoint.
    /// </summary>
    [JsonPropertyName("RegistrationState")]
    public required RegistrationState RegistrationState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionDetails")]
    public DestinationEndpointConnectionDetails? ConnectionDetails { get; init; }

    /// <summary>
    /// The connection state of the destination endpoint. Valid values include the following: CONNECTED – The destination endpoint is connected to a source endpoint. DISCONNECTED – The destination endpoint isn't connected to a source endpoint. CONNECTING – The destination endpoint is connecting to a source endpoint. DISCONNECTING – The destination endpoint is disconnecting from a source endpoint.
    /// </summary>
    [JsonPropertyName("ConnectionState")]
    public required ConnectionState ConnectionState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the source endpoint that is connected to the destination endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedSource")]
    public string? ConnectedSource { get; init; }

    /// <summary>
    /// The type of decryption used for the destination endpoint connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DecryptionType")]
    public DecryptionType? DecryptionType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DecryptionConfiguration")]
    public EndpointEncryptionConfiguration? DecryptionConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("AssociatedResourceDetails")]
    public required DestinationEndpointAssociatedResourceDetails AssociatedResourceDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags associated with the destination endpoint. Each tag is a key-value pair.
    /// </summary>
    [JsonPropertyName("Tags")]
    public required IReadOnlyDictionary<string, string> Tags
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DestinationEndpoint? other)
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
            && DestinationType.ValueEquals(other.DestinationType)
            && Configuration.ValueEquals(other.Configuration)
            && ResourceShareOwnership.ValueEquals(other.ResourceShareOwnership)
            && ResourceShareDetails.ValueEquals(other.ResourceShareDetails)
            && RegistrationState.ValueEquals(other.RegistrationState)
            && ConnectionDetails.ValueEquals(other.ConnectionDetails)
            && ConnectionState.ValueEquals(other.ConnectionState)
            && ConnectedSource.ValueEquals(other.ConnectedSource)
            && DecryptionType.ValueEquals(other.DecryptionType)
            && DecryptionConfiguration.ValueEquals(other.DecryptionConfiguration)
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
        hash.AddValue(DestinationType);
        hash.AddValue(Configuration);
        hash.AddValue(ResourceShareOwnership);
        hash.AddValue(ResourceShareDetails);
        hash.AddValue(RegistrationState);
        hash.AddValue(ConnectionDetails);
        hash.AddValue(ConnectionState);
        hash.AddValue(ConnectedSource);
        hash.AddValue(DecryptionType);
        hash.AddValue(DecryptionConfiguration);
        hash.AddValue(AssociatedResourceDetails);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
