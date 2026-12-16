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
using AmazonMediaconnect.Requests.Operations;

namespace AmazonMediaconnect.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Flow Vpc Interfaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddFlowVpcInterfacesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddFlowVpcInterfaces2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds VPC interfaces to a flow.
    /// </remarks>
    public Task<AddFlowVpcInterfacesResponse> AddFlowVpcInterfaces2(AddFlowVpcInterfaces2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/vpcInterfaces"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddFlowVpcInterfacesResponse>(),
            AddFlowVpcInterfaces2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Flow Vpc Interfaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddFlowVpcInterfacesResponse"/> of <see cref="AddFlowVpcInterfaces2Error"/> instance.</returns>
    /// <remarks>
    /// Adds VPC interfaces to a flow.
    /// </remarks>
    public Task<ApiResult<AddFlowVpcInterfacesResponse, AddFlowVpcInterfaces2Error>> AddFlowVpcInterfaces2AsResult(AddFlowVpcInterfaces2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/vpcInterfaces"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddFlowVpcInterfacesResponse>(),
            AddFlowVpcInterfaces2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetRouterInputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetRouterInputApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about multiple router inputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<BatchGetRouterInputResponse> BatchGetRouterInput(BatchGetRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerInputs"),
            [],
            [new Param("arns", request.Arns)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchGetRouterInputResponse>(),
            BatchGetRouterInputApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetRouterInputResponse"/> of <see cref="BatchGetRouterInputApiError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about multiple router inputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<BatchGetRouterInputResponse, BatchGetRouterInputApiError>> BatchGetRouterInputAsResult(BatchGetRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerInputs"),
            [],
            [new Param("arns", request.Arns)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchGetRouterInputResponse>(),
            BatchGetRouterInputApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetRouterNetworkInterfaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetRouterNetworkInterfaceApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about multiple router network interfaces in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<BatchGetRouterNetworkInterfaceResponse> BatchGetRouterNetworkInterface(BatchGetRouterNetworkInterfaceRequest request,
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
            BatchGetRouterNetworkInterfaceApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Router Network Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetRouterNetworkInterfaceResponse"/> of <see cref="BatchGetRouterNetworkInterfaceApiError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about multiple router network interfaces in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<BatchGetRouterNetworkInterfaceResponse, BatchGetRouterNetworkInterfaceApiError>> BatchGetRouterNetworkInterfaceAsResult(BatchGetRouterNetworkInterfaceRequest request,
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
            BatchGetRouterNetworkInterfaceApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetRouterOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetRouterOutputApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about multiple router outputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<BatchGetRouterOutputResponse> BatchGetRouterOutput(BatchGetRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerOutputs"),
            [],
            [new Param("arns", request.Arns)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchGetRouterOutputResponse>(),
            BatchGetRouterOutputApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetRouterOutputResponse"/> of <see cref="BatchGetRouterOutputApiError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about multiple router outputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<BatchGetRouterOutputResponse, BatchGetRouterOutputApiError>> BatchGetRouterOutputAsResult(BatchGetRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerOutputs"),
            [],
            [new Param("arns", request.Arns)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchGetRouterOutputResponse>(),
            BatchGetRouterOutputApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetSourceEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetSourceEndpointApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about multiple source endpoints in a single request.
    /// </remarks>
    public Task<BatchGetSourceEndpointResponse> BatchGetSourceEndpoint(BatchGetSourceEndpointRequest request,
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
            BatchGetSourceEndpointApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Source Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetSourceEndpointResponse"/> of <see cref="BatchGetSourceEndpointApiError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about multiple source endpoints in a single request.
    /// </remarks>
    public Task<ApiResult<BatchGetSourceEndpointResponse, BatchGetSourceEndpointApiError>> BatchGetSourceEndpointAsResult(BatchGetSourceEndpointRequest request,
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
            BatchGetSourceEndpointApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Connect Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConnectEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConnectEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Connects a source endpoint to a destination endpoint.
    /// </remarks>
    public Task<ConnectEndpointsResponse> ConnectEndpoints(ConnectEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/connectEndpoints/{DestinationEndpointArn}"),
            [new TemplateParam("DestinationEndpointArn", request.DestinationEndpointArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConnectEndpointsResponse>(),
            ConnectEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Connect Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ConnectEndpointsResponse"/> of <see cref="ConnectEndpointsError"/> instance.</returns>
    /// <remarks>
    /// Connects a source endpoint to a destination endpoint.
    /// </remarks>
    public Task<ApiResult<ConnectEndpointsResponse, ConnectEndpointsError>> ConnectEndpointsAsResult(ConnectEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/connectEndpoints/{DestinationEndpointArn}"),
            [new TemplateParam("DestinationEndpointArn", request.DestinationEndpointArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConnectEndpointsResponse>(),
            ConnectEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Flow Source Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeFlowSourceMetadataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeFlowSourceMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The DescribeFlowSourceMetadata API is used to view information about the flow's source transport stream and programs. This API displays status messages about the flow's source as well as details about the program's video, audio, and other data.
    /// </remarks>
    public Task<DescribeFlowSourceMetadataResponse> DescribeFlowSourceMetadata(DescribeFlowSourceMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/source-metadata"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeFlowSourceMetadataResponse>(),
            DescribeFlowSourceMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Flow Source Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeFlowSourceMetadataResponse"/> of <see cref="DescribeFlowSourceMetadataError"/> instance.</returns>
    /// <remarks>
    /// The DescribeFlowSourceMetadata API is used to view information about the flow's source transport stream and programs. This API displays status messages about the flow's source as well as details about the program's video, audio, and other data.
    /// </remarks>
    public Task<ApiResult<DescribeFlowSourceMetadataResponse, DescribeFlowSourceMetadataError>> DescribeFlowSourceMetadataAsResult(DescribeFlowSourceMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/source-metadata"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeFlowSourceMetadataResponse>(),
            DescribeFlowSourceMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Flow Source Thumbnail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeFlowSourceThumbnailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeFlowSourceThumbnailError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the thumbnail for the flow source.
    /// </remarks>
    public Task<DescribeFlowSourceThumbnailResponse> DescribeFlowSourceThumbnail(DescribeFlowSourceThumbnailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/source-thumbnail"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeFlowSourceThumbnailResponse>(),
            DescribeFlowSourceThumbnailError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Flow Source Thumbnail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeFlowSourceThumbnailResponse"/> of <see cref="DescribeFlowSourceThumbnailError"/> instance.</returns>
    /// <remarks>
    /// Describes the thumbnail for the flow source.
    /// </remarks>
    public Task<ApiResult<DescribeFlowSourceThumbnailResponse, DescribeFlowSourceThumbnailError>> DescribeFlowSourceThumbnailAsResult(DescribeFlowSourceThumbnailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/source-thumbnail"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeFlowSourceThumbnailResponse>(),
            DescribeFlowSourceThumbnailError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disconnect Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DisconnectEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisconnectEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disconnects a source endpoint from a destination endpoint.
    /// </remarks>
    public Task<DisconnectEndpointsResponse> DisconnectEndpoints(DisconnectEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/disconnectEndpoints/{DestinationEndpointArn}"),
            [new TemplateParam("DestinationEndpointArn", request.DestinationEndpointArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DisconnectEndpointsResponse>(),
            DisconnectEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disconnect Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DisconnectEndpointsResponse"/> of <see cref="DisconnectEndpointsError"/> instance.</returns>
    /// <remarks>
    /// Disconnects a source endpoint from a destination endpoint.
    /// </remarks>
    public Task<ApiResult<DisconnectEndpointsResponse, DisconnectEndpointsError>> DisconnectEndpointsAsResult(DisconnectEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/disconnectEndpoints/{DestinationEndpointArn}"),
            [new TemplateParam("DestinationEndpointArn", request.DestinationEndpointArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DisconnectEndpointsResponse>(),
            DisconnectEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Router Input Source Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRouterInputSourceMetadataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRouterInputSourceMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed metadata information about a specific router input source, including stream details and connection state.
    /// </remarks>
    public Task<GetRouterInputSourceMetadataResponse> GetRouterInputSourceMetadata(GetRouterInputSourceMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerInput/{Arn}/source-metadata"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouterInputSourceMetadataResponse>(),
            GetRouterInputSourceMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Router Input Source Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetRouterInputSourceMetadataResponse"/> of <see cref="GetRouterInputSourceMetadataError"/> instance.</returns>
    /// <remarks>
    /// Retrieves detailed metadata information about a specific router input source, including stream details and connection state.
    /// </remarks>
    public Task<ApiResult<GetRouterInputSourceMetadataResponse, GetRouterInputSourceMetadataError>> GetRouterInputSourceMetadataAsResult(GetRouterInputSourceMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerInput/{Arn}/source-metadata"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouterInputSourceMetadataResponse>(),
            GetRouterInputSourceMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Router Input Thumbnail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRouterInputThumbnailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRouterInputThumbnailError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the thumbnail for a router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<GetRouterInputThumbnailResponse> GetRouterInputThumbnail(GetRouterInputThumbnailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerInput/{Arn}/thumbnail"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouterInputThumbnailResponse>(),
            GetRouterInputThumbnailError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Router Input Thumbnail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetRouterInputThumbnailResponse"/> of <see cref="GetRouterInputThumbnailError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the thumbnail for a router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<GetRouterInputThumbnailResponse, GetRouterInputThumbnailError>> GetRouterInputThumbnailAsResult(GetRouterInputThumbnailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerInput/{Arn}/thumbnail"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouterInputThumbnailResponse>(),
            GetRouterInputThumbnailError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Router Inputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRouterInputsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRouterInputsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of router inputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ListRouterInputsResponse> ListRouterInputs(ListRouterInputsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerInputs"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListRouterInputsResponse>(),
            ListRouterInputsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Router Inputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRouterInputsResponse"/> of <see cref="ListRouterInputsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of router inputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<ListRouterInputsResponse, ListRouterInputsError>> ListRouterInputsAsResult(ListRouterInputsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerInputs"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListRouterInputsResponse>(),
            ListRouterInputsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListRouterNetworkInterfacesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of router network interfaces in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ListRouterNetworkInterfacesResponse> ListRouterNetworkInterfaces(ListRouterNetworkInterfacesRequest request,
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
            ListRouterNetworkInterfacesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Router Network Interfaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRouterNetworkInterfacesResponse"/> of <see cref="ListRouterNetworkInterfacesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of router network interfaces in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<ListRouterNetworkInterfacesResponse, ListRouterNetworkInterfacesError>> ListRouterNetworkInterfacesAsResult(ListRouterNetworkInterfacesRequest request,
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
            ListRouterNetworkInterfacesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Router Outputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRouterOutputsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRouterOutputsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of router outputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ListRouterOutputsResponse> ListRouterOutputs(ListRouterOutputsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerOutputs"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListRouterOutputsResponse>(),
            ListRouterOutputsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Router Outputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRouterOutputsResponse"/> of <see cref="ListRouterOutputsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of router outputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<ListRouterOutputsResponse, ListRouterOutputsError>> ListRouterOutputsAsResult(ListRouterOutputsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerOutputs"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListRouterOutputsResponse>(),
            ListRouterOutputsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListSourceEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of the source endpoints in your account. The results are paginated. Use the NextToken value that's returned to retrieve additional results.
    /// </remarks>
    public Task<ListSourceEndpointsResponse> ListSourceEndpoints(ListSourceEndpointsRequest request,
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
            ListSourceEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Source Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSourceEndpointsResponse"/> of <see cref="ListSourceEndpointsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of the source endpoints in your account. The results are paginated. Use the NextToken value that's returned to retrieve additional results.
    /// </remarks>
    public Task<ApiResult<ListSourceEndpointsResponse, ListSourceEndpointsError>> ListSourceEndpointsAsResult(ListSourceEndpointsRequest request,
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
            ListSourceEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Vpc Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemoveFlowVpcInterfaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveFlowVpcInterface2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a VPC Interface from an existing flow. This request can be made only on a VPC interface that does not have a Source or Output associated with it. If the VPC interface is referenced by a Source or Output, you must first delete or update the Source or Output to no longer reference the VPC interface.
    /// </remarks>
    public Task<RemoveFlowVpcInterfaceResponse> RemoveFlowVpcInterface2(RemoveFlowVpcInterface2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/vpcInterfaces/{VpcInterfaceName}"),
            [
                new TemplateParam("FlowArn", request.FlowArn),
                new TemplateParam("VpcInterfaceName", request.VpcInterfaceName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveFlowVpcInterfaceResponse>(),
            RemoveFlowVpcInterface2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Vpc Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveFlowVpcInterfaceResponse"/> of <see cref="RemoveFlowVpcInterface2Error"/> instance.</returns>
    /// <remarks>
    /// Removes a VPC Interface from an existing flow. This request can be made only on a VPC interface that does not have a Source or Output associated with it. If the VPC interface is referenced by a Source or Output, you must first delete or update the Source or Output to no longer reference the VPC interface.
    /// </remarks>
    public Task<ApiResult<RemoveFlowVpcInterfaceResponse, RemoveFlowVpcInterface2Error>> RemoveFlowVpcInterface2AsResult(RemoveFlowVpcInterface2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/vpcInterfaces/{VpcInterfaceName}"),
            [
                new TemplateParam("FlowArn", request.FlowArn),
                new TemplateParam("VpcInterfaceName", request.VpcInterfaceName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveFlowVpcInterfaceResponse>(),
            RemoveFlowVpcInterface2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBridgeState2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the bridge state.
    /// </remarks>
    public Task<UpdateBridgeStateResponse> UpdateBridgeState2(UpdateBridgeState2Request request,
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
            UpdateBridgeState2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Bridge State
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateBridgeStateResponse"/> of <see cref="UpdateBridgeState2Error"/> instance.</returns>
    /// <remarks>
    /// Updates the bridge state.
    /// </remarks>
    public Task<ApiResult<UpdateBridgeStateResponse, UpdateBridgeState2Error>> UpdateBridgeState2AsResult(UpdateBridgeState2Request request,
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
            UpdateBridgeState2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
