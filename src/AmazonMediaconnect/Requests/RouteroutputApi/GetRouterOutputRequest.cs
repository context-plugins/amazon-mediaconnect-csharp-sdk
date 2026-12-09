namespace AmazonMediaconnect.Requests.RouteroutputApi;

/// <summary>
/// The inputs of the GetRouterOutput operation.
/// </summary>
public sealed record GetRouterOutputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router output that you want to retrieve information about.
    /// </summary>
    public required string Arn { get; init; }
}
