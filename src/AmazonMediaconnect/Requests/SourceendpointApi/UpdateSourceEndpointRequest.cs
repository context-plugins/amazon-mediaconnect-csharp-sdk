using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.SourceendpointApi;

/// <summary>
/// The inputs of the UpdateSourceEndpoint operation.
/// </summary>
public sealed record UpdateSourceEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the source endpoint to update.
    /// </summary>
    public required string Arn { get; init; }

    public V1SourceEndpointRequestUpdateSourceEndpoint? Body { get; init; }
}
