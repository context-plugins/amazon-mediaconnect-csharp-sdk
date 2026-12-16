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
using AmazonMediaconnect.Requests.Gateways;

namespace AmazonMediaconnect.Api;

public sealed class Gateways
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Gateways(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Gateway
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateGatewayResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateGatewayError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new gateway. The request must include at least one network (up to four).
    /// </remarks>
    public Task<CreateGatewayResponse> CreateGateway(CreateGatewayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/gateways"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateGatewayResponse>(),
            CreateGatewayError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Gateway
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateGatewayResponse"/> of <see cref="CreateGatewayError"/> instance.</returns>
    /// <remarks>
    /// Creates a new gateway. The request must include at least one network (up to four).
    /// </remarks>
    public Task<ApiResult<CreateGatewayResponse, CreateGatewayError>> CreateGatewayAsResult(CreateGatewayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/gateways"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateGatewayResponse>(),
            CreateGatewayError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Gateway
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteGatewayResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteGatewayError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a gateway. Before you can delete a gateway, you must deregister its instances and delete its bridges.
    /// </remarks>
    public Task<DeleteGatewayResponse> DeleteGateway(DeleteGatewayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/gateways/{GatewayArn}"),
            [new TemplateParam("GatewayArn", request.GatewayArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteGatewayResponse>(),
            DeleteGatewayError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Gateway
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteGatewayResponse"/> of <see cref="DeleteGatewayError"/> instance.</returns>
    /// <remarks>
    /// Deletes a gateway. Before you can delete a gateway, you must deregister its instances and delete its bridges.
    /// </remarks>
    public Task<ApiResult<DeleteGatewayResponse, DeleteGatewayError>> DeleteGatewayAsResult(DeleteGatewayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/gateways/{GatewayArn}"),
            [new TemplateParam("GatewayArn", request.GatewayArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteGatewayResponse>(),
            DeleteGatewayError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Gateway
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeGatewayResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeGatewayError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays the details of a gateway. The response includes the gateway Amazon Resource Name (ARN), name, and CIDR blocks, as well as details about the networks.
    /// </remarks>
    public Task<DescribeGatewayResponse> DescribeGateway(DescribeGatewayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/gateways/{GatewayArn}"),
            [new TemplateParam("GatewayArn", request.GatewayArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeGatewayResponse>(),
            DescribeGatewayError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Gateway
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeGatewayResponse"/> of <see cref="DescribeGatewayError"/> instance.</returns>
    /// <remarks>
    /// Displays the details of a gateway. The response includes the gateway Amazon Resource Name (ARN), name, and CIDR blocks, as well as details about the networks.
    /// </remarks>
    public Task<ApiResult<DescribeGatewayResponse, DescribeGatewayError>> DescribeGatewayAsResult(DescribeGatewayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/gateways/{GatewayArn}"),
            [new TemplateParam("GatewayArn", request.GatewayArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeGatewayResponse>(),
            DescribeGatewayError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Gateways
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListGatewaysResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListGatewaysError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays a list of gateways that are associated with this account. This request returns a paginated result.
    /// </remarks>
    public Task<ListGatewaysResponse> ListGateways(ListGatewaysRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/gateways"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGatewaysResponse>(),
            ListGatewaysError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Gateways
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListGatewaysResponse"/> of <see cref="ListGatewaysError"/> instance.</returns>
    /// <remarks>
    /// Displays a list of gateways that are associated with this account. This request returns a paginated result.
    /// </remarks>
    public Task<ApiResult<ListGatewaysResponse, ListGatewaysError>> ListGatewaysAsResult(ListGatewaysRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/gateways"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGatewaysResponse>(),
            ListGatewaysError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
