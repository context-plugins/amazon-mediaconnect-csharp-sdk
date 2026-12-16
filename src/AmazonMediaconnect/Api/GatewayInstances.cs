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
using AmazonMediaconnect.Requests.GatewayInstances;

namespace AmazonMediaconnect.Api;

public sealed class GatewayInstances
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal GatewayInstances(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Deregister Gateway Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeregisterGatewayInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeregisterGatewayInstanceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deregisters an instance. Before you deregister an instance, all bridges running on the instance must be stopped. If you want to deregister an instance without stopping the bridges, you must use the --force option.
    /// </remarks>
    public Task<DeregisterGatewayInstanceResponse> DeregisterGatewayInstance(DeregisterGatewayInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/gateway-instances/{GatewayInstanceArn}"),
            [new TemplateParam("GatewayInstanceArn", request.GatewayInstanceArn)],
            [new Param("force", request.Force)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeregisterGatewayInstanceResponse>(),
            DeregisterGatewayInstanceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Gateway Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeregisterGatewayInstanceResponse"/> of <see cref="DeregisterGatewayInstanceError"/> instance.</returns>
    /// <remarks>
    /// Deregisters an instance. Before you deregister an instance, all bridges running on the instance must be stopped. If you want to deregister an instance without stopping the bridges, you must use the --force option.
    /// </remarks>
    public Task<ApiResult<DeregisterGatewayInstanceResponse, DeregisterGatewayInstanceError>> DeregisterGatewayInstanceAsResult(DeregisterGatewayInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/gateway-instances/{GatewayInstanceArn}"),
            [new TemplateParam("GatewayInstanceArn", request.GatewayInstanceArn)],
            [new Param("force", request.Force)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeregisterGatewayInstanceResponse>(),
            DeregisterGatewayInstanceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Gateway Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeGatewayInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeGatewayInstanceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays the details of an instance.
    /// </remarks>
    public Task<DescribeGatewayInstanceResponse> DescribeGatewayInstance(DescribeGatewayInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/gateway-instances/{GatewayInstanceArn}"),
            [new TemplateParam("GatewayInstanceArn", request.GatewayInstanceArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeGatewayInstanceResponse>(),
            DescribeGatewayInstanceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Gateway Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeGatewayInstanceResponse"/> of <see cref="DescribeGatewayInstanceError"/> instance.</returns>
    /// <remarks>
    /// Displays the details of an instance.
    /// </remarks>
    public Task<ApiResult<DescribeGatewayInstanceResponse, DescribeGatewayInstanceError>> DescribeGatewayInstanceAsResult(DescribeGatewayInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/gateway-instances/{GatewayInstanceArn}"),
            [new TemplateParam("GatewayInstanceArn", request.GatewayInstanceArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeGatewayInstanceResponse>(),
            DescribeGatewayInstanceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Gateway Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListGatewayInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListGatewayInstancesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays a list of instances associated with the Amazon Web Services account. This request returns a paginated result. You can use the filterArn property to display only the instances associated with the selected Gateway Amazon Resource Name (ARN).
    /// </remarks>
    public Task<ListGatewayInstancesResponse> ListGatewayInstances(ListGatewayInstancesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/gateway-instances"),
            [],
            [
                new Param("filterArn", request.FilterArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGatewayInstancesResponse>(),
            ListGatewayInstancesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Gateway Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListGatewayInstancesResponse"/> of <see cref="ListGatewayInstancesError"/> instance.</returns>
    /// <remarks>
    /// Displays a list of instances associated with the Amazon Web Services account. This request returns a paginated result. You can use the filterArn property to display only the instances associated with the selected Gateway Amazon Resource Name (ARN).
    /// </remarks>
    public Task<ApiResult<ListGatewayInstancesResponse, ListGatewayInstancesError>> ListGatewayInstancesAsResult(ListGatewayInstancesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/gateway-instances"),
            [],
            [
                new Param("filterArn", request.FilterArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGatewayInstancesResponse>(),
            ListGatewayInstancesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Gateway Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateGatewayInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateGatewayInstanceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing gateway instance.
    /// </remarks>
    public Task<UpdateGatewayInstanceResponse> UpdateGatewayInstance(UpdateGatewayInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/gateway-instances/{GatewayInstanceArn}"),
            [new TemplateParam("GatewayInstanceArn", request.GatewayInstanceArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateGatewayInstanceResponse>(),
            UpdateGatewayInstanceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Gateway Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateGatewayInstanceResponse"/> of <see cref="UpdateGatewayInstanceError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing gateway instance.
    /// </remarks>
    public Task<ApiResult<UpdateGatewayInstanceResponse, UpdateGatewayInstanceError>> UpdateGatewayInstanceAsResult(UpdateGatewayInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/gateway-instances/{GatewayInstanceArn}"),
            [new TemplateParam("GatewayInstanceArn", request.GatewayInstanceArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateGatewayInstanceResponse>(),
            UpdateGatewayInstanceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
