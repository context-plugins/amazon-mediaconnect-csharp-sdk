using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonMediaconnect.Core;
using AmazonMediaconnect.Core.Exceptions;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Core.Request;
using AmazonMediaconnect.Core.Response;
using AmazonMediaconnect.Errors;
using AmazonMediaconnect.Models;
using AmazonMediaconnect.Requests.Mediastreams;

namespace AmazonMediaconnect.Api;

public sealed class Mediastreams
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Mediastreams(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Flow Media Streams
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddFlowMediaStreamsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddFlowMediaStreams2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds media streams to an existing flow. After you add a media stream to a flow, you can associate it with a source and/or an output that uses the ST 2110 JPEG XS or CDI protocol.
    /// </remarks>
    public Task<AddFlowMediaStreamsResponse> AddFlowMediaStreams2(AddFlowMediaStreams2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/mediaStreams"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddFlowMediaStreamsResponse>(),
            AddFlowMediaStreams2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Flow Media Streams
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddFlowMediaStreamsResponse"/> of <see cref="AddFlowMediaStreams2Error"/> instance.</returns>
    /// <remarks>
    /// Adds media streams to an existing flow. After you add a media stream to a flow, you can associate it with a source and/or an output that uses the ST 2110 JPEG XS or CDI protocol.
    /// </remarks>
    public Task<ApiResult<AddFlowMediaStreamsResponse, AddFlowMediaStreams2Error>> AddFlowMediaStreams2AsResult(AddFlowMediaStreams2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/mediaStreams"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddFlowMediaStreamsResponse>(),
            AddFlowMediaStreams2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Media Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemoveFlowMediaStreamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveFlowMediaStream2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a media stream from a flow. This action is only available if the media stream is not associated with a source or output.
    /// </remarks>
    public Task<RemoveFlowMediaStreamResponse> RemoveFlowMediaStream2(RemoveFlowMediaStream2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/mediaStreams/{MediaStreamName}"),
            [
                new TemplateParam("FlowArn", request.FlowArn),
                new TemplateParam("MediaStreamName", request.MediaStreamName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveFlowMediaStreamResponse>(),
            RemoveFlowMediaStream2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Media Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveFlowMediaStreamResponse"/> of <see cref="RemoveFlowMediaStream2Error"/> instance.</returns>
    /// <remarks>
    /// Removes a media stream from a flow. This action is only available if the media stream is not associated with a source or output.
    /// </remarks>
    public Task<ApiResult<RemoveFlowMediaStreamResponse, RemoveFlowMediaStream2Error>> RemoveFlowMediaStream2AsResult(RemoveFlowMediaStream2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/mediaStreams/{MediaStreamName}"),
            [
                new TemplateParam("FlowArn", request.FlowArn),
                new TemplateParam("MediaStreamName", request.MediaStreamName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveFlowMediaStreamResponse>(),
            RemoveFlowMediaStream2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Media Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateFlowMediaStreamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFlowMediaStream2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing media stream.
    /// </remarks>
    public Task<UpdateFlowMediaStreamResponse> UpdateFlowMediaStream2(UpdateFlowMediaStream2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/mediaStreams/{MediaStreamName}"),
            [
                new TemplateParam("FlowArn", request.FlowArn),
                new TemplateParam("MediaStreamName", request.MediaStreamName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFlowMediaStreamResponse>(),
            UpdateFlowMediaStream2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Media Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateFlowMediaStreamResponse"/> of <see cref="UpdateFlowMediaStream2Error"/> instance.</returns>
    /// <remarks>
    /// Updates an existing media stream.
    /// </remarks>
    public Task<ApiResult<UpdateFlowMediaStreamResponse, UpdateFlowMediaStream2Error>> UpdateFlowMediaStream2AsResult(UpdateFlowMediaStream2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/mediaStreams/{MediaStreamName}"),
            [
                new TemplateParam("FlowArn", request.FlowArn),
                new TemplateParam("MediaStreamName", request.MediaStreamName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFlowMediaStreamResponse>(),
            UpdateFlowMediaStream2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
