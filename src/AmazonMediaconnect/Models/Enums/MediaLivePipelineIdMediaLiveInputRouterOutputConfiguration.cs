using System;
using System.Text.Json.Serialization;
using AmazonMediaconnect.Core.Enum;

namespace AmazonMediaconnect.Models.Enums;

/// <summary>
/// The index of the MediaLive pipeline to connect to this router output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MediaLivePipelineIdMediaLiveInputRouterOutputConfiguration>))]
public sealed class MediaLivePipelineIdMediaLiveInputRouterOutputConfiguration : OpenStringEnum<MediaLivePipelineIdMediaLiveInputRouterOutputConfiguration>
{
    private MediaLivePipelineIdMediaLiveInputRouterOutputConfiguration(string value) : base(value)
    {
    }

    public static readonly MediaLivePipelineIdMediaLiveInputRouterOutputConfiguration Pipeline0 = new("PIPELINE_0");

    public static readonly MediaLivePipelineIdMediaLiveInputRouterOutputConfiguration Pipeline1 = new("PIPELINE_1");

    public TResult Match<TResult>(Func<TResult> onPipeline0,
        Func<TResult> onPipeline1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pipeline0 => onPipeline0(),
            _ when this == Pipeline1 => onPipeline1(),
            _ => otherwise(Value)
        };

    public void Match(Action onPipeline0, Action onPipeline1, Action<string> otherwise)
    {
        if (this == Pipeline0) onPipeline0();
        else if (this == Pipeline1) onPipeline1();
        else otherwise(Value);
    }
}
