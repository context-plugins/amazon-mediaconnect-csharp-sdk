using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The encoding profile to use when transcoding the NDI source content to a transport stream. You can change this value while the flow is running.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncodingProfile>))]
public sealed class EncodingProfile : OpenStringEnum<EncodingProfile>
{
    private EncodingProfile(string value) : base(value)
    {
    }

    public static readonly EncodingProfile DistributionH264Default = new("DISTRIBUTION_H264_DEFAULT");

    public static readonly EncodingProfile ContributionH264Default = new("CONTRIBUTION_H264_DEFAULT");

    public TResult Match<TResult>(Func<TResult> onDistributionH264Default,
        Func<TResult> onContributionH264Default,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DistributionH264Default => onDistributionH264Default(),
            _ when this == ContributionH264Default => onContributionH264Default(),
            _ => otherwise(Value)
        };

    public void Match(Action onDistributionH264Default, Action onContributionH264Default, Action<string> otherwise)
    {
        if (this == DistributionH264Default) onDistributionH264Default();
        else if (this == ContributionH264Default) onContributionH264Default();
        else otherwise(Value);
    }
}
