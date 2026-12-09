namespace AmazonMediaconnect.Requests.RouterinputApi;

/// <summary>
/// The inputs of the DeleteRouterInput operation.
/// </summary>
public sealed record DeleteRouterInputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router input that you want to delete.
    /// </summary>
    public required string Arn { get; init; }
}
