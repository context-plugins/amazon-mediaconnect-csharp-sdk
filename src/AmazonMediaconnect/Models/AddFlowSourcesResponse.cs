using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Extensions;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect.Models;

public record AddFlowSourcesResponse
{
    /// <summary>
    /// The ARN of the flow that these sources were added to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowArn")]
    public string? FlowArn { get; init; }

    /// <summary>
    /// The details of the newly added sources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sources")]
    public IReadOnlyList<Source>? Sources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddFlowSourcesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlowArn.ValueEquals(other.FlowArn)
            && Sources.ValueEquals(other.Sources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlowArn);
        hash.AddValue(Sources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
