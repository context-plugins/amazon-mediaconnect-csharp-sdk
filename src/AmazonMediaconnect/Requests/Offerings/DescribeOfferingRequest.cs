namespace AmazonMediaconnect.Requests.Offerings;

/// <summary>
/// The inputs of the DescribeOffering operation.
/// </summary>
public sealed record DescribeOfferingRequest
{
    /// <summary>
    /// The ARN of the offering.
    /// </summary>
    public required string OfferingArn { get; init; }
}
