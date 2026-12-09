using System.Collections.Generic;

namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetRouterOutput operation.
/// </summary>
public sealed record BatchGetRouterOutputRequest
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of the router outputs you want to retrieve information about.
    /// </summary>
    public required IReadOnlyList<string> Arns { get; init; }
}
