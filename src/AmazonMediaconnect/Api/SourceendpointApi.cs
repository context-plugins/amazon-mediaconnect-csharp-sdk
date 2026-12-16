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
using AmazonMediaconnect.Requests.SourceendpointApi;

namespace AmazonMediaconnect.Api;

public sealed class SourceendpointApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SourceendpointApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetSourceEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetSourceEndpoint2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about multiple source endpoints in a single request.
    /// </remarks>
    public Task<BatchGetSourceEndpointResponse> BatchGetSourceEndpoint2(BatchGetSourceEndpoint2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sourceEndpoints"),
            [],
            [new Param("arns", request.Arns)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchGetSourceEndpointResponse>(),
            BatchGetSourceEndpoint2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetSourceEndpointResponse"/> of <see cref="BatchGetSourceEndpoint2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about multiple source endpoints in a single request.
    /// </remarks>
    public Task<ApiResult<BatchGetSourceEndpointResponse, BatchGetSourceEndpoint2Error>> BatchGetSourceEndpoint2AsResult(BatchGetSourceEndpoint2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/sourceEndpoints"),
            [],
            [new Param("arns", request.Arns)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchGetSourceEndpointResponse>(),
            BatchGetSourceEndpoint2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeregisterSourceEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeregisterSourceEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deregisters a source endpoint from MediaConnect.
    /// </remarks>
    public Task<DeregisterSourceEndpointResponse> DeregisterSourceEndpoint(DeregisterSourceEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sourceEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeregisterSourceEndpointResponse>(),
            DeregisterSourceEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeregisterSourceEndpointResponse"/> of <see cref="DeregisterSourceEndpointError"/> instance.</returns>
    /// <remarks>
    /// Deregisters a source endpoint from MediaConnect.
    /// </remarks>
    public Task<ApiResult<DeregisterSourceEndpointResponse, DeregisterSourceEndpointError>> DeregisterSourceEndpointAsResult(DeregisterSourceEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/sourceEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeregisterSourceEndpointResponse>(),
            DeregisterSourceEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSourceEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSourceEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a source endpoint.
    /// </remarks>
    public Task<GetSourceEndpointResponse> GetSourceEndpoint(GetSourceEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sourceEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSourceEndpointResponse>(),
            GetSourceEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSourceEndpointResponse"/> of <see cref="GetSourceEndpointError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a source endpoint.
    /// </remarks>
    public Task<ApiResult<GetSourceEndpointResponse, GetSourceEndpointError>> GetSourceEndpointAsResult(GetSourceEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/sourceEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSourceEndpointResponse>(),
            GetSourceEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Source Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSourceEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSourceEndpoints2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of the source endpoints in your account. The results are paginated. Use the NextToken value that's returned to retrieve additional results.
    /// </remarks>
    public Task<ListSourceEndpointsResponse> ListSourceEndpoints2(ListSourceEndpoints2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sourceEndpoints"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSourceEndpointsResponse>(),
            ListSourceEndpoints2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Source Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSourceEndpointsResponse"/> of <see cref="ListSourceEndpoints2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of the source endpoints in your account. The results are paginated. Use the NextToken value that's returned to retrieve additional results.
    /// </remarks>
    public Task<ApiResult<ListSourceEndpointsResponse, ListSourceEndpoints2Error>> ListSourceEndpoints2AsResult(ListSourceEndpoints2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/sourceEndpoints"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSourceEndpointsResponse>(),
            ListSourceEndpoints2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterSourceEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterSourceEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Registers a new source endpoint in MediaConnect.
    /// </remarks>
    public Task<RegisterSourceEndpointResponse> RegisterSourceEndpoint(RegisterSourceEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sourceEndpoint"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterSourceEndpointResponse>(),
            RegisterSourceEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RegisterSourceEndpointResponse"/> of <see cref="RegisterSourceEndpointError"/> instance.</returns>
    /// <remarks>
    /// Registers a new source endpoint in MediaConnect.
    /// </remarks>
    public Task<ApiResult<RegisterSourceEndpointResponse, RegisterSourceEndpointError>> RegisterSourceEndpointAsResult(RegisterSourceEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/sourceEndpoint"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterSourceEndpointResponse>(),
            RegisterSourceEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateSourceEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSourceEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration of a source endpoint.
    /// </remarks>
    public Task<UpdateSourceEndpointResponse> UpdateSourceEndpoint(UpdateSourceEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sourceEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSourceEndpointResponse>(),
            UpdateSourceEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateSourceEndpointResponse"/> of <see cref="UpdateSourceEndpointError"/> instance.</returns>
    /// <remarks>
    /// Updates the configuration of a source endpoint.
    /// </remarks>
    public Task<ApiResult<UpdateSourceEndpointResponse, UpdateSourceEndpointError>> UpdateSourceEndpointAsResult(UpdateSourceEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/sourceEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSourceEndpointResponse>(),
            UpdateSourceEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
