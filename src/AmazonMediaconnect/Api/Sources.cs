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
using AmazonMediaconnect.Requests.Sources;

namespace AmazonMediaconnect.Api;

public sealed class Sources
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Sources(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Bridge Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddBridgeSourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddBridgeSources2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds sources to an existing bridge.
    /// </remarks>
    public Task<AddBridgeSourcesResponse> AddBridgeSources2(AddBridgeSources2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges/{BridgeArn}/sources"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddBridgeSourcesResponse>(),
            AddBridgeSources2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Bridge Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddBridgeSourcesResponse"/> of <see cref="AddBridgeSources2Error"/> instance.</returns>
    /// <remarks>
    /// Adds sources to an existing bridge.
    /// </remarks>
    public Task<ApiResult<AddBridgeSourcesResponse, AddBridgeSources2Error>> AddBridgeSources2AsResult(AddBridgeSources2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges/{BridgeArn}/sources"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddBridgeSourcesResponse>(),
            AddBridgeSources2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Flow Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddFlowSourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddFlowSources3Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds sources to a flow.
    /// </remarks>
    public Task<AddFlowSourcesResponse> AddFlowSources3(AddFlowSources3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/source"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddFlowSourcesResponse>(),
            AddFlowSources3Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Flow Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddFlowSourcesResponse"/> of <see cref="AddFlowSources3Error"/> instance.</returns>
    /// <remarks>
    /// Adds sources to a flow.
    /// </remarks>
    public Task<ApiResult<AddFlowSourcesResponse, AddFlowSources3Error>> AddFlowSources3AsResult(AddFlowSources3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/source"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddFlowSourcesResponse>(),
            AddFlowSources3Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Bridge Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemoveBridgeSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveBridgeSource2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a source from a bridge.
    /// </remarks>
    public Task<RemoveBridgeSourceResponse> RemoveBridgeSource2(RemoveBridgeSource2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges/{BridgeArn}/sources/{SourceName}"),
            [new TemplateParam("BridgeArn", request.BridgeArn), new TemplateParam("SourceName", request.SourceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveBridgeSourceResponse>(),
            RemoveBridgeSource2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Bridge Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveBridgeSourceResponse"/> of <see cref="RemoveBridgeSource2Error"/> instance.</returns>
    /// <remarks>
    /// Removes a source from a bridge.
    /// </remarks>
    public Task<ApiResult<RemoveBridgeSourceResponse, RemoveBridgeSource2Error>> RemoveBridgeSource2AsResult(RemoveBridgeSource2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges/{BridgeArn}/sources/{SourceName}"),
            [new TemplateParam("BridgeArn", request.BridgeArn), new TemplateParam("SourceName", request.SourceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveBridgeSourceResponse>(),
            RemoveBridgeSource2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemoveFlowSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveFlowSource3Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a source from an existing flow. This request can be made only if there is more than one source on the flow.
    /// </remarks>
    public Task<RemoveFlowSourceResponse> RemoveFlowSource3(RemoveFlowSource3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/source/{SourceArn}"),
            [new TemplateParam("FlowArn", request.FlowArn), new TemplateParam("SourceArn", request.SourceArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveFlowSourceResponse>(),
            RemoveFlowSource3Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveFlowSourceResponse"/> of <see cref="RemoveFlowSource3Error"/> instance.</returns>
    /// <remarks>
    /// Removes a source from an existing flow. This request can be made only if there is more than one source on the flow.
    /// </remarks>
    public Task<ApiResult<RemoveFlowSourceResponse, RemoveFlowSource3Error>> RemoveFlowSource3AsResult(RemoveFlowSource3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/source/{SourceArn}"),
            [new TemplateParam("FlowArn", request.FlowArn), new TemplateParam("SourceArn", request.SourceArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveFlowSourceResponse>(),
            RemoveFlowSource3Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Bridge Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateBridgeSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBridgeSource2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing bridge source.
    /// </remarks>
    public Task<UpdateBridgeSourceResponse> UpdateBridgeSource2(UpdateBridgeSource2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges/{BridgeArn}/sources/{SourceName}"),
            [new TemplateParam("BridgeArn", request.BridgeArn), new TemplateParam("SourceName", request.SourceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBridgeSourceResponse>(),
            UpdateBridgeSource2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Bridge Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateBridgeSourceResponse"/> of <see cref="UpdateBridgeSource2Error"/> instance.</returns>
    /// <remarks>
    /// Updates an existing bridge source.
    /// </remarks>
    public Task<ApiResult<UpdateBridgeSourceResponse, UpdateBridgeSource2Error>> UpdateBridgeSource2AsResult(UpdateBridgeSource2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges/{BridgeArn}/sources/{SourceName}"),
            [new TemplateParam("BridgeArn", request.BridgeArn), new TemplateParam("SourceName", request.SourceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBridgeSourceResponse>(),
            UpdateBridgeSource2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateFlowSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFlowSource3Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the source of a flow. Because UpdateFlowSources and UpdateFlow are separate operations, you can't change both the source type AND the flow size in a single request. If you have a MEDIUM flow and you want to change the flow source to NDI®: First, use the UpdateFlow operation to upgrade the flow size to LARGE. After that, you can then use the UpdateFlowSource operation to configure the NDI source. If you're switching from an NDI source to a transport stream (TS) source and want to downgrade the flow size: First, use the UpdateFlowSource operation to change the flow source type. After that, you can then use the UpdateFlow operation to downgrade the flow size to MEDIUM.
    /// </remarks>
    public Task<UpdateFlowSourceResponse> UpdateFlowSource3(UpdateFlowSource3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/source/{SourceArn}"),
            [new TemplateParam("FlowArn", request.FlowArn), new TemplateParam("SourceArn", request.SourceArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFlowSourceResponse>(),
            UpdateFlowSource3Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateFlowSourceResponse"/> of <see cref="UpdateFlowSource3Error"/> instance.</returns>
    /// <remarks>
    /// Updates the source of a flow. Because UpdateFlowSources and UpdateFlow are separate operations, you can't change both the source type AND the flow size in a single request. If you have a MEDIUM flow and you want to change the flow source to NDI®: First, use the UpdateFlow operation to upgrade the flow size to LARGE. After that, you can then use the UpdateFlowSource operation to configure the NDI source. If you're switching from an NDI source to a transport stream (TS) source and want to downgrade the flow size: First, use the UpdateFlowSource operation to change the flow source type. After that, you can then use the UpdateFlow operation to downgrade the flow size to MEDIUM.
    /// </remarks>
    public Task<ApiResult<UpdateFlowSourceResponse, UpdateFlowSource3Error>> UpdateFlowSource3AsResult(UpdateFlowSource3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/source/{SourceArn}"),
            [new TemplateParam("FlowArn", request.FlowArn), new TemplateParam("SourceArn", request.SourceArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFlowSourceResponse>(),
            UpdateFlowSource3Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
