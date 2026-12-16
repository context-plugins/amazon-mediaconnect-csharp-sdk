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
using AmazonMediaconnect.Requests.RouternetworkinterfaceApi;

namespace AmazonMediaconnect.Api;

public sealed class RouternetworkinterfaceApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RouternetworkinterfaceApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetRouterNetworkInterfaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetRouterNetworkInterface2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about multiple router network interfaces in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<BatchGetRouterNetworkInterfaceResponse> BatchGetRouterNetworkInterface2(BatchGetRouterNetworkInterface2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerNetworkInterfaces"),
            [],
            [new Param("arns", request.Arns)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchGetRouterNetworkInterfaceResponse>(),
            BatchGetRouterNetworkInterface2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetRouterNetworkInterfaceResponse"/> of <see cref="BatchGetRouterNetworkInterface2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about multiple router network interfaces in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<BatchGetRouterNetworkInterfaceResponse, BatchGetRouterNetworkInterface2Error>> BatchGetRouterNetworkInterface2AsResult(BatchGetRouterNetworkInterface2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerNetworkInterfaces"),
            [],
            [new Param("arns", request.Arns)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchGetRouterNetworkInterfaceResponse>(),
            BatchGetRouterNetworkInterface2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRouterNetworkInterfaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRouterNetworkInterfaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new router network interface in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<CreateRouterNetworkInterfaceResponse> CreateRouterNetworkInterface(CreateRouterNetworkInterfaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerNetworkInterface"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRouterNetworkInterfaceResponse>(),
            CreateRouterNetworkInterfaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRouterNetworkInterfaceResponse"/> of <see cref="CreateRouterNetworkInterfaceError"/> instance.</returns>
    /// <remarks>
    /// Creates a new router network interface in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<CreateRouterNetworkInterfaceResponse, CreateRouterNetworkInterfaceError>> CreateRouterNetworkInterfaceAsResult(CreateRouterNetworkInterfaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerNetworkInterface"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRouterNetworkInterfaceResponse>(),
            CreateRouterNetworkInterfaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteRouterNetworkInterfaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRouterNetworkInterfaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a router network interface from AWS Elemental MediaConnect.
    /// </remarks>
    public Task<DeleteRouterNetworkInterfaceResponse> DeleteRouterNetworkInterface(DeleteRouterNetworkInterfaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerNetworkInterface/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRouterNetworkInterfaceResponse>(),
            DeleteRouterNetworkInterfaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteRouterNetworkInterfaceResponse"/> of <see cref="DeleteRouterNetworkInterfaceError"/> instance.</returns>
    /// <remarks>
    /// Deletes a router network interface from AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<DeleteRouterNetworkInterfaceResponse, DeleteRouterNetworkInterfaceError>> DeleteRouterNetworkInterfaceAsResult(DeleteRouterNetworkInterfaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerNetworkInterface/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRouterNetworkInterfaceResponse>(),
            DeleteRouterNetworkInterfaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRouterNetworkInterfaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRouterNetworkInterfaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific router network interface in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<GetRouterNetworkInterfaceResponse> GetRouterNetworkInterface(GetRouterNetworkInterfaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerNetworkInterface/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouterNetworkInterfaceResponse>(),
            GetRouterNetworkInterfaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetRouterNetworkInterfaceResponse"/> of <see cref="GetRouterNetworkInterfaceError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a specific router network interface in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<GetRouterNetworkInterfaceResponse, GetRouterNetworkInterfaceError>> GetRouterNetworkInterfaceAsResult(GetRouterNetworkInterfaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerNetworkInterface/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouterNetworkInterfaceResponse>(),
            GetRouterNetworkInterfaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Router Network Interfaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRouterNetworkInterfacesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRouterNetworkInterfaces2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of router network interfaces in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ListRouterNetworkInterfacesResponse> ListRouterNetworkInterfaces2(ListRouterNetworkInterfaces2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerNetworkInterfaces"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListRouterNetworkInterfacesResponse>(),
            ListRouterNetworkInterfaces2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Router Network Interfaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRouterNetworkInterfacesResponse"/> of <see cref="ListRouterNetworkInterfaces2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of router network interfaces in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<ListRouterNetworkInterfacesResponse, ListRouterNetworkInterfaces2Error>> ListRouterNetworkInterfaces2AsResult(ListRouterNetworkInterfaces2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerNetworkInterfaces"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListRouterNetworkInterfacesResponse>(),
            ListRouterNetworkInterfaces2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRouterNetworkInterfaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRouterNetworkInterfaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration of an existing router network interface in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<UpdateRouterNetworkInterfaceResponse> UpdateRouterNetworkInterface(UpdateRouterNetworkInterfaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerNetworkInterface/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRouterNetworkInterfaceResponse>(),
            UpdateRouterNetworkInterfaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateRouterNetworkInterfaceResponse"/> of <see cref="UpdateRouterNetworkInterfaceError"/> instance.</returns>
    /// <remarks>
    /// Updates the configuration of an existing router network interface in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<UpdateRouterNetworkInterfaceResponse, UpdateRouterNetworkInterfaceError>> UpdateRouterNetworkInterfaceAsResult(UpdateRouterNetworkInterfaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerNetworkInterface/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRouterNetworkInterfaceResponse>(),
            UpdateRouterNetworkInterfaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
