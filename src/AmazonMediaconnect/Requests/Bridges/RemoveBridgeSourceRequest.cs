namespace AmazonMediaconnect.Requests.Bridges;

/// <summary>
/// The inputs of the RemoveBridgeSource operation.
/// </summary>
public sealed record RemoveBridgeSourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to update.
    /// </summary>
    public required string BridgeArn { get; init; }

    /// <summary>
    /// The name of the bridge source that you want to remove.
    /// </summary>
    public required string SourceName { get; init; }
}
