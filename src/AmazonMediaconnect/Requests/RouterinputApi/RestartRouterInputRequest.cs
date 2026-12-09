namespace AmazonMediaconnect.Requests.RouterinputApi;

/// <summary>
/// The inputs of the RestartRouterInput operation.
/// </summary>
public sealed record RestartRouterInputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router input that you want to restart.
    /// </summary>
    public required string Arn { get; init; }
}
