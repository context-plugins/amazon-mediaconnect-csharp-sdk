using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record Reservation
{
    /// <summary>
    /// The type of currency that is used for billing. The currencyCode used for your reservation is US dollars.
    /// </summary>
    [JsonPropertyName("CurrencyCode")]
    public required string CurrencyCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The length of time that this reservation is active. MediaConnect defines this value in the offering.
    /// </summary>
    [JsonPropertyName("Duration")]
    public required int Duration { get; init; }

    /// <summary>
    /// The unit of measurement for the duration of the reservation. MediaConnect defines this value in the offering.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("DurationUnits")]
    public string DurationUnits { get; private init; } = "MONTHS";

    /// <summary>
    /// The day and time that this reservation expires. This value is calculated based on the start date and time that you set and the offering's duration.
    /// </summary>
    [JsonPropertyName("End")]
    public required string End
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) that MediaConnect assigns to the offering.
    /// </summary>
    [JsonPropertyName("OfferingArn")]
    public required string OfferingArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the offering. MediaConnect defines this value in the offering.
    /// </summary>
    [JsonPropertyName("OfferingDescription")]
    public required string OfferingDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The cost of a single unit. This value, in combination with priceUnits, makes up the rate. MediaConnect defines this value in the offering.
    /// </summary>
    [JsonPropertyName("PricePerUnit")]
    public required string PricePerUnit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unit of measurement that is used for billing. This value, in combination with pricePerUnit, makes up the rate. MediaConnect defines this value in the offering.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("PriceUnits")]
    public string PriceUnits { get; private init; } = "HOURLY";

    /// <summary>
    /// The Amazon Resource Name (ARN) that MediaConnect assigns to the reservation when you purchase an offering.
    /// </summary>
    [JsonPropertyName("ReservationArn")]
    public required string ReservationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name that you assigned to the reservation when you purchased the offering.
    /// </summary>
    [JsonPropertyName("ReservationName")]
    public required string ReservationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of your reservation.
    /// </summary>
    [JsonPropertyName("ReservationState")]
    public required ReservationState ReservationState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ResourceSpecification")]
    public required ResourceSpecification ResourceSpecification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The day and time that the reservation becomes active. You set this value when you purchase the offering.
    /// </summary>
    [JsonPropertyName("Start")]
    public required string Start
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
