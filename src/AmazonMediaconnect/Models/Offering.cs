using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record Offering
{
    /// <summary>
    /// The type of currency that is used for billing. The currencyCode used for all reservations is US dollars.
    /// </summary>
    [JsonPropertyName("CurrencyCode")]
    public required string CurrencyCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The length of time that your reservation would be active.
    /// </summary>
    [JsonPropertyName("Duration")]
    public required int Duration { get; init; }

    /// <summary>
    /// The unit of measurement for the duration of the offering.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("DurationUnits")]
    public string DurationUnits { get; private init; } = "MONTHS";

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
    /// A description of the offering.
    /// </summary>
    [JsonPropertyName("OfferingDescription")]
    public required string OfferingDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The cost of a single unit. This value, in combination with priceUnits, makes up the rate.
    /// </summary>
    [JsonPropertyName("PricePerUnit")]
    public required string PricePerUnit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unit of measurement that is used for billing. This value, in combination with pricePerUnit, makes up the rate.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("PriceUnits")]
    public string PriceUnits { get; private init; } = "HOURLY";

    [JsonPropertyName("ResourceSpecification")]
    public required ResourceSpecification ResourceSpecification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
