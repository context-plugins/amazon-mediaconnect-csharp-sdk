namespace AmazonMediaconnect.Requests.RouteroutputApi;

/// <summary>
/// The inputs of the StartRouterOutput operation.
/// </summary>
public sealed record StartRouterOutputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router output that you want to start.
    /// </summary>
    public required string Arn { get; init; }
}
