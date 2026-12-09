using System.Collections.Generic;

namespace AmazonMediaconnect.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource that you want to untag.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The keys of the tags to be removed.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
