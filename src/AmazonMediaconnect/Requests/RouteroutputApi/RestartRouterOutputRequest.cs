namespace AmazonMediaconnect.Requests.RouteroutputApi;

/// <summary>
/// The inputs of the RestartRouterOutput operation.
/// </summary>
public sealed record RestartRouterOutputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router output that you want to restart.
    /// </summary>
    public required string Arn { get; init; }
}
