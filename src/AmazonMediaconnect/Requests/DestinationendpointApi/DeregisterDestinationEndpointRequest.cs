namespace AmazonMediaconnect.Requests.DestinationendpointApi;

/// <summary>
/// The inputs of the DeregisterDestinationEndpoint operation.
/// </summary>
public sealed record DeregisterDestinationEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the destination endpoint to deregister.
    /// </summary>
    public required string Arn { get; init; }
}
