using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models.Enums;

namespace AmazonMediaconnect.Models;

public record ColorInformation
{
    /// <summary>
    /// The color primaries that the video stream uses (for example, BT709 or BT2020).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Colorimetry")]
    public ColorimetryAwsMediaConnectOperationsApi? Colorimetry { get; init; }

    /// <summary>
    /// The transfer characteristics that the video stream uses (for example, BT601, BT709, BT2100_PQ, or BT2100_HLG).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransferCharacteristics")]
    public TransferCharacteristics? TransferCharacteristics { get; init; }

    /// <summary>
    /// The YCbCr matrix coefficients that the video stream uses (for example, BT709 or BT2020_NCL).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatrixCoefficients")]
    public MatrixCoefficients? MatrixCoefficients { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
