namespace AmazonMediaconnect.Requests.Reservations;

/// <summary>
/// The inputs of the DescribeReservation operation.
/// </summary>
public sealed record DescribeReservationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the offering.
    /// </summary>
    public required string ReservationArn { get; init; }
}
