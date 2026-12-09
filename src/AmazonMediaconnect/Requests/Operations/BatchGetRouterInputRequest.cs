using System.Collections.Generic;

namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetRouterInput operation.
/// </summary>
public sealed record BatchGetRouterInputRequest
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of the router inputs you want to retrieve information about.
    /// </summary>
    public required IReadOnlyList<string> Arns { get; init; }
}
