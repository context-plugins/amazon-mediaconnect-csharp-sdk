namespace AmazonMediaconnect.Requests.RouteroutputApi;

/// <summary>
/// The inputs of the DeleteRouterOutput operation.
/// </summary>
public sealed record DeleteRouterOutputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router output that you want to delete.
    /// </summary>
    public required string Arn { get; init; }
}
