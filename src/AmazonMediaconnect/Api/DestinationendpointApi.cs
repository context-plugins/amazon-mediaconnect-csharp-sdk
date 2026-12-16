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
using AmazonMediaconnect.Requests.DestinationendpointApi;

namespace AmazonMediaconnect.Api;

public sealed class DestinationendpointApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DestinationendpointApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Destination Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetDestinationEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetDestinationEndpointApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about multiple destination endpoints in a single request.
    /// </remarks>
    public Task<BatchGetDestinationEndpointResponse> BatchGetDestinationEndpoint(BatchGetDestinationEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/destinationEndpoints"),
            [],
            [new Param("arns", request.Arns)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchGetDestinationEndpointResponse>(),
            BatchGetDestinationEndpointApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Destination Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetDestinationEndpointResponse"/> of <see cref="BatchGetDestinationEndpointApiError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about multiple destination endpoints in a single request.
    /// </remarks>
    public Task<ApiResult<BatchGetDestinationEndpointResponse, BatchGetDestinationEndpointApiError>> BatchGetDestinationEndpointAsResult(BatchGetDestinationEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/destinationEndpoints"),
            [],
            [new Param("arns", request.Arns)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchGetDestinationEndpointResponse>(),
            BatchGetDestinationEndpointApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Destination Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeregisterDestinationEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeregisterDestinationEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deregisters a destination endpoint from MediaConnect.
    /// </remarks>
    public Task<DeregisterDestinationEndpointResponse> DeregisterDestinationEndpoint(DeregisterDestinationEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/destinationEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeregisterDestinationEndpointResponse>(),
            DeregisterDestinationEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Destination Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeregisterDestinationEndpointResponse"/> of <see cref="DeregisterDestinationEndpointError"/> instance.</returns>
    /// <remarks>
    /// Deregisters a destination endpoint from MediaConnect.
    /// </remarks>
    public Task<ApiResult<DeregisterDestinationEndpointResponse, DeregisterDestinationEndpointError>> DeregisterDestinationEndpointAsResult(DeregisterDestinationEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/destinationEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeregisterDestinationEndpointResponse>(),
            DeregisterDestinationEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Destination Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDestinationEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDestinationEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a destination endpoint.
    /// </remarks>
    public Task<GetDestinationEndpointResponse> GetDestinationEndpoint(GetDestinationEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/destinationEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDestinationEndpointResponse>(),
            GetDestinationEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Destination Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDestinationEndpointResponse"/> of <see cref="GetDestinationEndpointError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a destination endpoint.
    /// </remarks>
    public Task<ApiResult<GetDestinationEndpointResponse, GetDestinationEndpointError>> GetDestinationEndpointAsResult(GetDestinationEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/destinationEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDestinationEndpointResponse>(),
            GetDestinationEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Destination Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDestinationEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDestinationEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of the destination endpoints in your account. The results are paginated. Use the NextToken value that's returned to retrieve additional results.
    /// </remarks>
    public Task<ListDestinationEndpointsResponse> ListDestinationEndpoints(ListDestinationEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/destinationEndpoints"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDestinationEndpointsResponse>(),
            ListDestinationEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Destination Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDestinationEndpointsResponse"/> of <see cref="ListDestinationEndpointsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of the destination endpoints in your account. The results are paginated. Use the NextToken value that's returned to retrieve additional results.
    /// </remarks>
    public Task<ApiResult<ListDestinationEndpointsResponse, ListDestinationEndpointsError>> ListDestinationEndpointsAsResult(ListDestinationEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/destinationEndpoints"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDestinationEndpointsResponse>(),
            ListDestinationEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Destination Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterDestinationEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterDestinationEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Registers a new destination endpoint in MediaConnect.
    /// </remarks>
    public Task<RegisterDestinationEndpointResponse> RegisterDestinationEndpoint(RegisterDestinationEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/destinationEndpoint"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterDestinationEndpointResponse>(),
            RegisterDestinationEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Destination Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RegisterDestinationEndpointResponse"/> of <see cref="RegisterDestinationEndpointError"/> instance.</returns>
    /// <remarks>
    /// Registers a new destination endpoint in MediaConnect.
    /// </remarks>
    public Task<ApiResult<RegisterDestinationEndpointResponse, RegisterDestinationEndpointError>> RegisterDestinationEndpointAsResult(RegisterDestinationEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/destinationEndpoint"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterDestinationEndpointResponse>(),
            RegisterDestinationEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Destination Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDestinationEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDestinationEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration of a destination endpoint.
    /// </remarks>
    public Task<UpdateDestinationEndpointResponse> UpdateDestinationEndpoint(UpdateDestinationEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/destinationEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDestinationEndpointResponse>(),
            UpdateDestinationEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Destination Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDestinationEndpointResponse"/> of <see cref="UpdateDestinationEndpointError"/> instance.</returns>
    /// <remarks>
    /// Updates the configuration of a destination endpoint.
    /// </remarks>
    public Task<ApiResult<UpdateDestinationEndpointResponse, UpdateDestinationEndpointError>> UpdateDestinationEndpointAsResult(UpdateDestinationEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/destinationEndpoint/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDestinationEndpointResponse>(),
            UpdateDestinationEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
