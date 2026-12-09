namespace AmazonMediaconnect.Requests.SourceendpointApi;

/// <summary>
/// The inputs of the GetSourceEndpoint operation.
/// </summary>
public sealed record GetSourceEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the source endpoint to retrieve.
    /// </summary>
    public required string Arn { get; init; }
}
