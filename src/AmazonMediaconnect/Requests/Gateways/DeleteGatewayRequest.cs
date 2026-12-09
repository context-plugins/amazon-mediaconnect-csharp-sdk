namespace AmazonMediaconnect.Requests.Gateways;

/// <summary>
/// The inputs of the DeleteGateway operation.
/// </summary>
public sealed record DeleteGatewayRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway that you want to delete.
    /// </summary>
    public required string GatewayArn { get; init; }
}
