using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.RouteroutputApi;

/// <summary>
/// The inputs of the UpdateRouterOutput operation.
/// </summary>
public sealed record UpdateRouterOutputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router output that you want to update.
    /// </summary>
    public required string Arn { get; init; }

    public V1RouterOutputRequestUpdateRouterOutput? Body { get; init; }
}
