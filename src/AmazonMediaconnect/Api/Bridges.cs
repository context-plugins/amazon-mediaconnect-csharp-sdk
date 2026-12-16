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
using AmazonMediaconnect.Requests.Bridges;

namespace AmazonMediaconnect.Api;

public sealed class Bridges
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Bridges(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <exception cref="ApiException{TError}"> of <see cref="AddBridgeOutputsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds outputs to an existing bridge.
    /// </remarks>
    public Task<AddBridgeOutputsResponse> AddBridgeOutputs(AddBridgeOutputsRequest request,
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
            AddBridgeOutputsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Bridge Outputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddBridgeOutputsResponse"/> of <see cref="AddBridgeOutputsError"/> instance.</returns>
    /// <remarks>
    /// Adds outputs to an existing bridge.
    /// </remarks>
    public Task<ApiResult<AddBridgeOutputsResponse, AddBridgeOutputsError>> AddBridgeOutputsAsResult(AddBridgeOutputsRequest request,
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
            AddBridgeOutputsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Bridge Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddBridgeSourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddBridgeSourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds sources to an existing bridge.
    /// </remarks>
    public Task<AddBridgeSourcesResponse> AddBridgeSources(AddBridgeSourcesRequest request,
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
            AddBridgeSourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Bridge Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddBridgeSourcesResponse"/> of <see cref="AddBridgeSourcesError"/> instance.</returns>
    /// <remarks>
    /// Adds sources to an existing bridge.
    /// </remarks>
    public Task<ApiResult<AddBridgeSourcesResponse, AddBridgeSourcesError>> AddBridgeSourcesAsResult(AddBridgeSourcesRequest request,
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
            AddBridgeSourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Bridge
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateBridgeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBridgeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new bridge. The request must include one source.
    /// </remarks>
    public Task<CreateBridgeResponse> CreateBridge(CreateBridgeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateBridgeResponse>(),
            CreateBridgeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Bridge
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateBridgeResponse"/> of <see cref="CreateBridgeError"/> instance.</returns>
    /// <remarks>
    /// Creates a new bridge. The request must include one source.
    /// </remarks>
    public Task<ApiResult<CreateBridgeResponse, CreateBridgeError>> CreateBridgeAsResult(CreateBridgeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateBridgeResponse>(),
            CreateBridgeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Bridge
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteBridgeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteBridgeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a bridge. Before you can delete a bridge, you must stop the bridge.
    /// </remarks>
    public Task<DeleteBridgeResponse> DeleteBridge(DeleteBridgeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges/{BridgeArn}"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteBridgeResponse>(),
            DeleteBridgeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Bridge
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteBridgeResponse"/> of <see cref="DeleteBridgeError"/> instance.</returns>
    /// <remarks>
    /// Deletes a bridge. Before you can delete a bridge, you must stop the bridge.
    /// </remarks>
    public Task<ApiResult<DeleteBridgeResponse, DeleteBridgeError>> DeleteBridgeAsResult(DeleteBridgeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges/{BridgeArn}"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteBridgeResponse>(),
            DeleteBridgeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Bridge
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeBridgeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeBridgeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays the details of a bridge.
    /// </remarks>
    public Task<DescribeBridgeResponse> DescribeBridge(DescribeBridgeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges/{BridgeArn}"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeBridgeResponse>(),
            DescribeBridgeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Bridge
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeBridgeResponse"/> of <see cref="DescribeBridgeError"/> instance.</returns>
    /// <remarks>
    /// Displays the details of a bridge.
    /// </remarks>
    public Task<ApiResult<DescribeBridgeResponse, DescribeBridgeError>> DescribeBridgeAsResult(DescribeBridgeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges/{BridgeArn}"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeBridgeResponse>(),
            DescribeBridgeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Bridges
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBridgesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBridgesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays a list of bridges that are associated with this account and an optionally specified Amazon Resource Name (ARN). This request returns a paginated result.
    /// </remarks>
    public Task<ListBridgesResponse> ListBridges(ListBridgesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges"),
            [],
            [
                new Param("filterArn", request.FilterArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBridgesResponse>(),
            ListBridgesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Bridges
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListBridgesResponse"/> of <see cref="ListBridgesError"/> instance.</returns>
    /// <remarks>
    /// Displays a list of bridges that are associated with this account and an optionally specified Amazon Resource Name (ARN). This request returns a paginated result.
    /// </remarks>
    public Task<ApiResult<ListBridgesResponse, ListBridgesError>> ListBridgesAsResult(ListBridgesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges"),
            [],
            [
                new Param("filterArn", request.FilterArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBridgesResponse>(),
            ListBridgesError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveBridgeOutputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes an output from a bridge.
    /// </remarks>
    public Task<RemoveBridgeOutputResponse> RemoveBridgeOutput(RemoveBridgeOutputRequest request,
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
            RemoveBridgeOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Bridge Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveBridgeOutputResponse"/> of <see cref="RemoveBridgeOutputError"/> instance.</returns>
    /// <remarks>
    /// Removes an output from a bridge.
    /// </remarks>
    public Task<ApiResult<RemoveBridgeOutputResponse, RemoveBridgeOutputError>> RemoveBridgeOutputAsResult(RemoveBridgeOutputRequest request,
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
            RemoveBridgeOutputError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveBridgeSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a source from a bridge.
    /// </remarks>
    public Task<RemoveBridgeSourceResponse> RemoveBridgeSource(RemoveBridgeSourceRequest request,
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
            RemoveBridgeSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Bridge Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveBridgeSourceResponse"/> of <see cref="RemoveBridgeSourceError"/> instance.</returns>
    /// <remarks>
    /// Removes a source from a bridge.
    /// </remarks>
    public Task<ApiResult<RemoveBridgeSourceResponse, RemoveBridgeSourceError>> RemoveBridgeSourceAsResult(RemoveBridgeSourceRequest request,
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
            RemoveBridgeSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Bridge
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateBridgeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBridgeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the bridge.
    /// </remarks>
    public Task<UpdateBridgeResponse> UpdateBridge(UpdateBridgeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges/{BridgeArn}"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBridgeResponse>(),
            UpdateBridgeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Bridge
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateBridgeResponse"/> of <see cref="UpdateBridgeError"/> instance.</returns>
    /// <remarks>
    /// Updates the bridge.
    /// </remarks>
    public Task<ApiResult<UpdateBridgeResponse, UpdateBridgeError>> UpdateBridgeAsResult(UpdateBridgeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges/{BridgeArn}"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBridgeResponse>(),
            UpdateBridgeError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBridgeOutputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing bridge output.
    /// </remarks>
    public Task<UpdateBridgeOutputResponse> UpdateBridgeOutput(UpdateBridgeOutputRequest request,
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
            UpdateBridgeOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Bridge Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateBridgeOutputResponse"/> of <see cref="UpdateBridgeOutputError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing bridge output.
    /// </remarks>
    public Task<ApiResult<UpdateBridgeOutputResponse, UpdateBridgeOutputError>> UpdateBridgeOutputAsResult(UpdateBridgeOutputRequest request,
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
            UpdateBridgeOutputError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBridgeSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing bridge source.
    /// </remarks>
    public Task<UpdateBridgeSourceResponse> UpdateBridgeSource(UpdateBridgeSourceRequest request,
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
            UpdateBridgeSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Bridge Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateBridgeSourceResponse"/> of <see cref="UpdateBridgeSourceError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing bridge source.
    /// </remarks>
    public Task<ApiResult<UpdateBridgeSourceResponse, UpdateBridgeSourceError>> UpdateBridgeSourceAsResult(UpdateBridgeSourceRequest request,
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
            UpdateBridgeSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Bridge State
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateBridgeStateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBridgeStateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the bridge state.
    /// </remarks>
    public Task<UpdateBridgeStateResponse> UpdateBridgeState(UpdateBridgeStateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/bridges/{BridgeArn}/state"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBridgeStateResponse>(),
            UpdateBridgeStateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Bridge State
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateBridgeStateResponse"/> of <see cref="UpdateBridgeStateError"/> instance.</returns>
    /// <remarks>
    /// Updates the bridge state.
    /// </remarks>
    public Task<ApiResult<UpdateBridgeStateResponse, UpdateBridgeStateError>> UpdateBridgeStateAsResult(UpdateBridgeStateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/bridges/{BridgeArn}/state"),
            [new TemplateParam("BridgeArn", request.BridgeArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBridgeStateResponse>(),
            UpdateBridgeStateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
