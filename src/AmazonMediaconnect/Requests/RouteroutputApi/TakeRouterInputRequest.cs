using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.RouteroutputApi;

/// <summary>
/// The inputs of the TakeRouterInput operation.
/// </summary>
public sealed record TakeRouterInputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router output that you want to associate with a router input.
    /// </summary>
    public required string RouterOutputArn { get; init; }

    public V1RouterOutputTakeRouterInputRequest? Body { get; init; }
}
