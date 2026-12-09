using System.Collections.Generic;

namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetRouterNetworkInterface operation.
/// </summary>
public sealed record BatchGetRouterNetworkInterfaceRequest
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of the router network interfaces you want to retrieve information about.
    /// </summary>
    public required IReadOnlyList<string> Arns { get; init; }
}
