namespace AmazonMediaconnect.Requests.RouterinputApi;

/// <summary>
/// The inputs of the StartRouterInput operation.
/// </summary>
public sealed record StartRouterInputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router input that you want to start.
    /// </summary>
    public required string Arn { get; init; }
}
