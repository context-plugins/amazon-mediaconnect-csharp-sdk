namespace AmazonMediaconnect.Requests.GatewayInstances;

/// <summary>
/// The inputs of the DescribeGatewayInstance operation.
/// </summary>
public sealed record DescribeGatewayInstanceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway instance that you want to describe.
    /// </summary>
    public required string GatewayInstanceArn { get; init; }
}
