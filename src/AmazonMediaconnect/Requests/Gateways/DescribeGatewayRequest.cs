namespace AmazonMediaconnect.Requests.Gateways;

/// <summary>
/// The inputs of the DescribeGateway operation.
/// </summary>
public sealed record DescribeGatewayRequest
{
    /// <summary>
    /// The ARN of the gateway that you want to describe.
    /// </summary>
    public required string GatewayArn { get; init; }
}
