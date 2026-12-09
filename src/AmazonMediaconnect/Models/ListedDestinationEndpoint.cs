using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record ListedDestinationEndpoint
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
    /// The type of the destination endpoint. Valid values include the following: STANDARD – A destination endpoint that represents an external destination over a standard protocol, such as RTP, RIST, or SRT. ROUTER_INPUT – A destination endpoint that represents a router input.
    /// </summary>
    [JsonPropertyName("DestinationType")]
    public required DestinationType DestinationType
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
    /// The number of status messages for the destination endpoint.
    /// </summary>
    [JsonPropertyName("MessageCount")]
    public required int MessageCount { get; init; }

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
    /// The sharing state of the destination endpoint.
    /// </summary>
    [JsonPropertyName("ResourceShareState")]
    public required ResourceShareState ResourceShareState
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
    /// The connection state of the destination endpoint. Valid values include the following: CONNECTED – The destination endpoint is connected to a source endpoint. DISCONNECTED – The destination endpoint isn't connected to a source endpoint. CONNECTING – The destination endpoint is connecting to a source endpoint. DISCONNECTING – The destination endpoint is disconnecting from a source endpoint.
    /// </summary>
    [JsonPropertyName("ConnectionState")]
    public required ConnectionState ConnectionState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of decryption used for the destination endpoint connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DecryptionType")]
    public DecryptionType? DecryptionType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the source endpoint that is connected to the destination endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedSource")]
    public string? ConnectedSource { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource that is associated with the destination endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedResourceArn")]
    public string? AssociatedResourceArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
