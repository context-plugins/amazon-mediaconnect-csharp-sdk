namespace AmazonMediaconnect.Requests.DestinationendpointApi;

/// <summary>
/// The inputs of the GetDestinationEndpoint operation.
/// </summary>
public sealed record GetDestinationEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the destination endpoint to retrieve.
    /// </summary>
    public required string Arn { get; init; }
}
