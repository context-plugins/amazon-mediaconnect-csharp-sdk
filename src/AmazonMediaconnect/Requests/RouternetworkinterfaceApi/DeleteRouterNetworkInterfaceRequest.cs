namespace AmazonMediaconnect.Requests.RouternetworkinterfaceApi;

/// <summary>
/// The inputs of the DeleteRouterNetworkInterface operation.
/// </summary>
public sealed record DeleteRouterNetworkInterfaceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router network interface that you want to delete.
    /// </summary>
    public required string Arn { get; init; }
}
