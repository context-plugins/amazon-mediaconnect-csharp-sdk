using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.RouternetworkinterfaceApi;

/// <summary>
/// The inputs of the UpdateRouterNetworkInterface operation.
/// </summary>
public sealed record UpdateRouterNetworkInterfaceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router network interface that you want to update.
    /// </summary>
    public required string Arn { get; init; }

    public V1RouterNetworkInterfaceRequestUpdateRouterNetworkInterface? Body { get; init; }
}
