using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record ListedSourceEndpoint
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
    /// The type of the source endpoint. Valid values include the following: STANDARD – A source endpoint that represents an external source over a standard protocol, such as RTP, RIST, or SRT. ROUTER_OUTPUT – A source endpoint that represents a router output.
    /// </summary>
    [JsonPropertyName("SourceType")]
    public required SourceTypeAwsMediaConnectOperationsApi SourceType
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
    /// The number of status messages for the source endpoint.
    /// </summary>
    [JsonPropertyName("MessageCount")]
    public required int MessageCount { get; init; }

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
    /// The sharing state of the source endpoint.
    /// </summary>
    [JsonPropertyName("ResourceShareState")]
    public required ResourceShareStateAwsMediaConnectOperationsApi ResourceShareState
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
    /// The type of encryption used for the source endpoint connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionType")]
    public EncryptionTypeSecretsmanager? EncryptionType { get; init; }

    /// <summary>
    /// The number of destination endpoints that are connected to the source endpoint.
    /// </summary>
    [JsonPropertyName("ConnectedDestinationCount")]
    public required int ConnectedDestinationCount { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource that is associated with the source endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedResourceArn")]
    public string? AssociatedResourceArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
