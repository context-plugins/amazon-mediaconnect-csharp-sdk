using System.Collections.Generic;

namespace AmazonMediaconnect.Requests.RouterinputApi;

/// <summary>
/// The inputs of the BatchGetRouterInput2 operation.
/// </summary>
public sealed record BatchGetRouterInput2Request
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of the router inputs you want to retrieve information about.
    /// </summary>
    public required IReadOnlyList<string> Arns { get; init; }
}
