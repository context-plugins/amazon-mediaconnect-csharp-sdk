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
using AmazonMediaconnect.Requests.Outputs;

namespace AmazonMediaconnect.Api;

public sealed class Outputs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Outputs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Bridge Outputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddBridgeOutputsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddBridgeOutputs2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds outputs to an existing bridge.
    /// </remarks>
    public Task<AddBridgeOutputsResponse> AddBridgeOutputs2(AddBridgeOutputs2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges/{BridgeArn}/outputs"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddBridgeOutputsResponse>(),
            AddBridgeOutputs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Bridge Outputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddBridgeOutputsResponse"/> of <see cref="AddBridgeOutputs2Error"/> instance.</returns>
    /// <remarks>
    /// Adds outputs to an existing bridge.
    /// </remarks>
    public Task<ApiResult<AddBridgeOutputsResponse, AddBridgeOutputs2Error>> AddBridgeOutputs2AsResult(AddBridgeOutputs2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges/{BridgeArn}/outputs"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddBridgeOutputsResponse>(),
            AddBridgeOutputs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Flow Outputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddFlowOutputsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddFlowOutputs2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds outputs to an existing flow. You can create up to 50 outputs per flow.
    /// </remarks>
    public Task<AddFlowOutputsResponse> AddFlowOutputs2(AddFlowOutputs2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/outputs"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddFlowOutputsResponse>(),
            AddFlowOutputs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Flow Outputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddFlowOutputsResponse"/> of <see cref="AddFlowOutputs2Error"/> instance.</returns>
    /// <remarks>
    /// Adds outputs to an existing flow. You can create up to 50 outputs per flow.
    /// </remarks>
    public Task<ApiResult<AddFlowOutputsResponse, AddFlowOutputs2Error>> AddFlowOutputs2AsResult(AddFlowOutputs2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/outputs"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddFlowOutputsResponse>(),
            AddFlowOutputs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Bridge Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemoveBridgeOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveBridgeOutput2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes an output from a bridge.
    /// </remarks>
    public Task<RemoveBridgeOutputResponse> RemoveBridgeOutput2(RemoveBridgeOutput2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges/{BridgeArn}/outputs/{OutputName}"),
            [new TemplateParam("BridgeArn", request.BridgeArn), new TemplateParam("OutputName", request.OutputName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveBridgeOutputResponse>(),
            RemoveBridgeOutput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Bridge Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveBridgeOutputResponse"/> of <see cref="RemoveBridgeOutput2Error"/> instance.</returns>
    /// <remarks>
    /// Removes an output from a bridge.
    /// </remarks>
    public Task<ApiResult<RemoveBridgeOutputResponse, RemoveBridgeOutput2Error>> RemoveBridgeOutput2AsResult(RemoveBridgeOutput2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges/{BridgeArn}/outputs/{OutputName}"),
            [new TemplateParam("BridgeArn", request.BridgeArn), new TemplateParam("OutputName", request.OutputName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveBridgeOutputResponse>(),
            RemoveBridgeOutput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemoveFlowOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveFlowOutput2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes an output from an existing flow. This request can be made only on an output that does not have an entitlement associated with it. If the output has an entitlement, you must revoke the entitlement instead. When an entitlement is revoked from a flow, the service automatically removes the associated output.
    /// </remarks>
    public Task<RemoveFlowOutputResponse> RemoveFlowOutput2(RemoveFlowOutput2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/outputs/{OutputArn}"),
            [new TemplateParam("FlowArn", request.FlowArn), new TemplateParam("OutputArn", request.OutputArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveFlowOutputResponse>(),
            RemoveFlowOutput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveFlowOutputResponse"/> of <see cref="RemoveFlowOutput2Error"/> instance.</returns>
    /// <remarks>
    /// Removes an output from an existing flow. This request can be made only on an output that does not have an entitlement associated with it. If the output has an entitlement, you must revoke the entitlement instead. When an entitlement is revoked from a flow, the service automatically removes the associated output.
    /// </remarks>
    public Task<ApiResult<RemoveFlowOutputResponse, RemoveFlowOutput2Error>> RemoveFlowOutput2AsResult(RemoveFlowOutput2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/outputs/{OutputArn}"),
            [new TemplateParam("FlowArn", request.FlowArn), new TemplateParam("OutputArn", request.OutputArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveFlowOutputResponse>(),
            RemoveFlowOutput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Bridge Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateBridgeOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBridgeOutput2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing bridge output.
    /// </remarks>
    public Task<UpdateBridgeOutputResponse> UpdateBridgeOutput2(UpdateBridgeOutput2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges/{BridgeArn}/outputs/{OutputName}"),
            [new TemplateParam("BridgeArn", request.BridgeArn), new TemplateParam("OutputName", request.OutputName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBridgeOutputResponse>(),
            UpdateBridgeOutput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Bridge Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateBridgeOutputResponse"/> of <see cref="UpdateBridgeOutput2Error"/> instance.</returns>
    /// <remarks>
    /// Updates an existing bridge output.
    /// </remarks>
    public Task<ApiResult<UpdateBridgeOutputResponse, UpdateBridgeOutput2Error>> UpdateBridgeOutput2AsResult(UpdateBridgeOutput2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges/{BridgeArn}/outputs/{OutputName}"),
            [new TemplateParam("BridgeArn", request.BridgeArn), new TemplateParam("OutputName", request.OutputName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBridgeOutputResponse>(),
            UpdateBridgeOutput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateFlowOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFlowOutput2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing flow output.
    /// </remarks>
    public Task<UpdateFlowOutputResponse> UpdateFlowOutput2(UpdateFlowOutput2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/outputs/{OutputArn}"),
            [new TemplateParam("FlowArn", request.FlowArn), new TemplateParam("OutputArn", request.OutputArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFlowOutputResponse>(),
            UpdateFlowOutput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateFlowOutputResponse"/> of <see cref="UpdateFlowOutput2Error"/> instance.</returns>
    /// <remarks>
    /// Updates an existing flow output.
    /// </remarks>
    public Task<ApiResult<UpdateFlowOutputResponse, UpdateFlowOutput2Error>> UpdateFlowOutput2AsResult(UpdateFlowOutput2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/outputs/{OutputArn}"),
            [new TemplateParam("FlowArn", request.FlowArn), new TemplateParam("OutputArn", request.OutputArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFlowOutputResponse>(),
            UpdateFlowOutput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
