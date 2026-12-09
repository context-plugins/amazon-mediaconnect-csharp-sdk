namespace AmazonMediaconnect.Requests.RouterinputApi;

/// <summary>
/// The inputs of the StopRouterInput operation.
/// </summary>
public sealed record StopRouterInputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router input that you want to stop.
    /// </summary>
    public required string Arn { get; init; }
}
