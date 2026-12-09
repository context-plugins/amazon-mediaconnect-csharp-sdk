using System.Collections.Generic;

namespace AmazonMediaconnect.Requests.Tags;

/// <summary>
/// The inputs of the UntagGlobalResource operation.
/// </summary>
public sealed record UntagGlobalResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the global resource to remove tags from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The keys of the tags to remove from the global resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
