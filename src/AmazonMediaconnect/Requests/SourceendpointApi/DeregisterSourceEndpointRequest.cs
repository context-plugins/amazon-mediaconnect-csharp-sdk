namespace AmazonMediaconnect.Requests.SourceendpointApi;

/// <summary>
/// The inputs of the DeregisterSourceEndpoint operation.
/// </summary>
public sealed record DeregisterSourceEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the source endpoint to deregister.
    /// </summary>
    public required string Arn { get; init; }
}
