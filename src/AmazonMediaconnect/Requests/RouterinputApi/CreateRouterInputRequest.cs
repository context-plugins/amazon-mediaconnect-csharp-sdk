using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.RouterinputApi;

/// <summary>
/// The inputs of the CreateRouterInput operation.
/// </summary>
public sealed record CreateRouterInputRequest
{
    public V1RouterInputRequest? Body { get; init; }
}
