namespace AmazonMediaconnect.Requests.RouterinputApi;

/// <summary>
/// The inputs of the GetRouterInput operation.
/// </summary>
public sealed record GetRouterInputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router input to retrieve information about.
    /// </summary>
    public required string Arn { get; init; }
}
