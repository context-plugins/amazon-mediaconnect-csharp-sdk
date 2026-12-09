using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Tags;

/// <summary>
/// The inputs of the TagGlobalResource operation.
/// </summary>
public sealed record TagGlobalResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the global resource to tag.
    /// </summary>
    public required string ResourceArn { get; init; }

    public TagsGlobalRequest? Body { get; init; }
}
