using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record TransportStreamProgram
{
    /// <summary>
    /// The Program Clock Reference (PCR) Packet ID (PID) as it is reported in the Program Association Table.
    /// </summary>
    [JsonPropertyName("PcrPid")]
    public required int PcrPid { get; init; }

    /// <summary>
    /// The program name as it is reported in the Program Association Table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramName")]
    public string? ProgramName { get; init; }

    /// <summary>
    /// The program number as it is reported in the Program Association Table.
    /// </summary>
    [JsonPropertyName("ProgramNumber")]
    public required int ProgramNumber { get; init; }

    /// <summary>
    /// The program Packet ID (PID) as it is reported in the Program Association Table.
    /// </summary>
    [JsonPropertyName("ProgramPid")]
    public required int ProgramPid { get; init; }

    /// <summary>
    /// The list of elementary transport streams in the program. The list includes video, audio, and data streams.
    /// </summary>
    [JsonPropertyName("Streams")]
    public required IReadOnlyList<TransportStream> Streams
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransportStreamProgram? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PcrPid.ValueEquals(other.PcrPid)
            && ProgramName.ValueEquals(other.ProgramName)
            && ProgramNumber.ValueEquals(other.ProgramNumber)
            && ProgramPid.ValueEquals(other.ProgramPid)
            && Streams.ValueEquals(other.Streams)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PcrPid);
        hash.AddValue(ProgramName);
        hash.AddValue(ProgramNumber);
        hash.AddValue(ProgramPid);
        hash.AddValue(Streams);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
