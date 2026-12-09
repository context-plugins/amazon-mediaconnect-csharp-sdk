using System.Collections.Generic;

namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetSourceEndpoint operation.
/// </summary>
public sealed record BatchGetSourceEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of one or more source endpoints to retrieve. You can specify from 1 to 20 ARNs.
    /// </summary>
    public required IReadOnlyList<string> Arns { get; init; }
}
