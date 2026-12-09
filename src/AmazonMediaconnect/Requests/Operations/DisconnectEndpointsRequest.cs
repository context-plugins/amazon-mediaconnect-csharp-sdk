using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the DisconnectEndpoints operation.
/// </summary>
public sealed record DisconnectEndpointsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the destination endpoint to disconnect.
    /// </summary>
    public required string DestinationEndpointArn { get; init; }

    public V1DisconnectEndpointsRequest? Body { get; init; }
}
