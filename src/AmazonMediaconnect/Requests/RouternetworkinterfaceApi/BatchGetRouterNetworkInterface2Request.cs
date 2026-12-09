using System.Collections.Generic;

namespace AmazonMediaconnect.Requests.RouternetworkinterfaceApi;

/// <summary>
/// The inputs of the BatchGetRouterNetworkInterface2 operation.
/// </summary>
public sealed record BatchGetRouterNetworkInterface2Request
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of the router network interfaces you want to retrieve information about.
    /// </summary>
    public required IReadOnlyList<string> Arns { get; init; }
}
