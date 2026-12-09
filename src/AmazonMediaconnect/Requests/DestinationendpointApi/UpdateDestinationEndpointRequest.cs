using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.DestinationendpointApi;

/// <summary>
/// The inputs of the UpdateDestinationEndpoint operation.
/// </summary>
public sealed record UpdateDestinationEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the destination endpoint to update.
    /// </summary>
    public required string Arn { get; init; }

    public V1DestinationEndpointRequestUpdateDestinationEndpoint? Body { get; init; }
}
