namespace AmazonMediaconnect.Requests.RouteroutputApi;

/// <summary>
/// The inputs of the StopRouterOutput operation.
/// </summary>
public sealed record StopRouterOutputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router output that you want to stop.
    /// </summary>
    public required string Arn { get; init; }
}
