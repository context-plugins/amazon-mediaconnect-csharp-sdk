using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Offerings;

/// <summary>
/// The inputs of the PurchaseOffering operation.
/// </summary>
public sealed record PurchaseOfferingRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the offering.
    /// </summary>
    public required string OfferingArn { get; init; }

    public V1OfferingsRequest? Body { get; init; }
}
