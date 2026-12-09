using System.Collections.Generic;

namespace AmazonMediaconnect.Requests.RouteroutputApi;

/// <summary>
/// The inputs of the BatchGetRouterOutput2 operation.
/// </summary>
public sealed record BatchGetRouterOutput2Request
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of the router outputs you want to retrieve information about.
    /// </summary>
    public required IReadOnlyList<string> Arns { get; init; }
}
