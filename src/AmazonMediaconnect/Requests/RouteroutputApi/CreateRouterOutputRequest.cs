using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.RouteroutputApi;

/// <summary>
/// The inputs of the CreateRouterOutput operation.
/// </summary>
public sealed record CreateRouterOutputRequest
{
    public V1RouterOutputRequest? Body { get; init; }
}
