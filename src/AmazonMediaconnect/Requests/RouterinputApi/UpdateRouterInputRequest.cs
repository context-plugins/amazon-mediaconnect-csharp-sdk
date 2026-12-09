using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.RouterinputApi;

/// <summary>
/// The inputs of the UpdateRouterInput operation.
/// </summary>
public sealed record UpdateRouterInputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router input that you want to update.
    /// </summary>
    public required string Arn { get; init; }

    public V1RouterInputRequestUpdateRouterInput? Body { get; init; }
}
