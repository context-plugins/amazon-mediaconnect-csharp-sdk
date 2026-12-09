using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the ConnectEndpoints operation.
/// </summary>
public sealed record ConnectEndpointsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the destination endpoint to connect.
    /// </summary>
    public required string DestinationEndpointArn { get; init; }

    public V1ConnectEndpointsRequest? Body { get; init; }
}
