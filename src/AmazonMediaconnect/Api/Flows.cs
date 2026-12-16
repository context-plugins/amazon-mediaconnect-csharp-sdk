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
using AmazonMediaconnect.Requests.Flows;

namespace AmazonMediaconnect.Api;

public sealed class Flows
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Flows(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <exception cref="ApiException{TError}"> of <see cref="AddFlowMediaStreamsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds media streams to an existing flow. After you add a media stream to a flow, you can associate it with a source and/or an output that uses the ST 2110 JPEG XS or CDI protocol.
    /// </remarks>
    public Task<AddFlowMediaStreamsResponse> AddFlowMediaStreams(AddFlowMediaStreamsRequest request,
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
            AddFlowMediaStreamsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Flow Media Streams
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddFlowMediaStreamsResponse"/> of <see cref="AddFlowMediaStreamsError"/> instance.</returns>
    /// <remarks>
    /// Adds media streams to an existing flow. After you add a media stream to a flow, you can associate it with a source and/or an output that uses the ST 2110 JPEG XS or CDI protocol.
    /// </remarks>
    public Task<ApiResult<AddFlowMediaStreamsResponse, AddFlowMediaStreamsError>> AddFlowMediaStreamsAsResult(AddFlowMediaStreamsRequest request,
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
            AddFlowMediaStreamsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="AddFlowOutputsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds outputs to an existing flow. You can create up to 50 outputs per flow.
    /// </remarks>
    public Task<AddFlowOutputsResponse> AddFlowOutputs(AddFlowOutputsRequest request,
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
            AddFlowOutputsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Flow Outputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddFlowOutputsResponse"/> of <see cref="AddFlowOutputsError"/> instance.</returns>
    /// <remarks>
    /// Adds outputs to an existing flow. You can create up to 50 outputs per flow.
    /// </remarks>
    public Task<ApiResult<AddFlowOutputsResponse, AddFlowOutputsError>> AddFlowOutputsAsResult(AddFlowOutputsRequest request,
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
            AddFlowOutputsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="AddFlowSourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds sources to a flow.
    /// </remarks>
    public Task<AddFlowSourcesResponse> AddFlowSources(AddFlowSourcesRequest request,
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
            AddFlowSourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Flow Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddFlowSourcesResponse"/> of <see cref="AddFlowSourcesError"/> instance.</returns>
    /// <remarks>
    /// Adds sources to a flow.
    /// </remarks>
    public Task<ApiResult<AddFlowSourcesResponse, AddFlowSourcesError>> AddFlowSourcesAsResult(AddFlowSourcesRequest request,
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
            AddFlowSourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Flow Vpc Interfaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddFlowVpcInterfacesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddFlowVpcInterfacesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds VPC interfaces to a flow.
    /// </remarks>
    public Task<AddFlowVpcInterfacesResponse> AddFlowVpcInterfaces(AddFlowVpcInterfacesRequest request,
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
            AddFlowVpcInterfacesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Flow Vpc Interfaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddFlowVpcInterfacesResponse"/> of <see cref="AddFlowVpcInterfacesError"/> instance.</returns>
    /// <remarks>
    /// Adds VPC interfaces to a flow.
    /// </remarks>
    public Task<ApiResult<AddFlowVpcInterfacesResponse, AddFlowVpcInterfacesError>> AddFlowVpcInterfacesAsResult(AddFlowVpcInterfacesRequest request,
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
            AddFlowVpcInterfacesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new flow. The request must include one source. The request optionally can include outputs (up to 50) and entitlements (up to 50).
    /// </remarks>
    public Task<CreateFlowResponse> CreateFlow(CreateFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFlowResponse>(),
            CreateFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateFlowResponse"/> of <see cref="CreateFlowError"/> instance.</returns>
    /// <remarks>
    /// Creates a new flow. The request must include one source. The request optionally can include outputs (up to 50) and entitlements (up to 50).
    /// </remarks>
    public Task<ApiResult<CreateFlowResponse, CreateFlowError>> CreateFlowAsResult(CreateFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFlowResponse>(),
            CreateFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a flow. Before you can delete a flow, you must stop the flow.
    /// </remarks>
    public Task<DeleteFlowResponse> DeleteFlow(DeleteFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteFlowResponse>(),
            DeleteFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteFlowResponse"/> of <see cref="DeleteFlowError"/> instance.</returns>
    /// <remarks>
    /// Deletes a flow. Before you can delete a flow, you must stop the flow.
    /// </remarks>
    public Task<ApiResult<DeleteFlowResponse, DeleteFlowError>> DeleteFlowAsResult(DeleteFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteFlowResponse>(),
            DeleteFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays the details of a flow. The response includes the flow Amazon Resource Name (ARN), name, and Availability Zone, as well as details about the source, outputs, and entitlements.
    /// </remarks>
    public Task<DescribeFlowResponse> DescribeFlow(DescribeFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeFlowResponse>(),
            DescribeFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeFlowResponse"/> of <see cref="DescribeFlowError"/> instance.</returns>
    /// <remarks>
    /// Displays the details of a flow. The response includes the flow Amazon Resource Name (ARN), name, and Availability Zone, as well as details about the source, outputs, and entitlements.
    /// </remarks>
    public Task<ApiResult<DescribeFlowResponse, DescribeFlowError>> DescribeFlowAsResult(DescribeFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeFlowResponse>(),
            DescribeFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Grant Flow Entitlements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GrantFlowEntitlementsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GrantFlowEntitlements2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Grants entitlements to an existing flow.
    /// </remarks>
    public Task<GrantFlowEntitlementsResponse> GrantFlowEntitlements2(GrantFlowEntitlements2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/entitlements"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GrantFlowEntitlementsResponse>(),
            GrantFlowEntitlements2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Grant Flow Entitlements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GrantFlowEntitlementsResponse"/> of <see cref="GrantFlowEntitlements2Error"/> instance.</returns>
    /// <remarks>
    /// Grants entitlements to an existing flow.
    /// </remarks>
    public Task<ApiResult<GrantFlowEntitlementsResponse, GrantFlowEntitlements2Error>> GrantFlowEntitlements2AsResult(GrantFlowEntitlements2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/entitlements"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GrantFlowEntitlementsResponse>(),
            GrantFlowEntitlements2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Flows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFlowsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFlowsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays a list of flows that are associated with this account. This request returns a paginated result.
    /// </remarks>
    public Task<ListFlowsResponse> ListFlows(ListFlowsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFlowsResponse>(),
            ListFlowsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Flows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListFlowsResponse"/> of <see cref="ListFlowsError"/> instance.</returns>
    /// <remarks>
    /// Displays a list of flows that are associated with this account. This request returns a paginated result.
    /// </remarks>
    public Task<ApiResult<ListFlowsResponse, ListFlowsError>> ListFlowsAsResult(ListFlowsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFlowsResponse>(),
            ListFlowsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveFlowMediaStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a media stream from a flow. This action is only available if the media stream is not associated with a source or output.
    /// </remarks>
    public Task<RemoveFlowMediaStreamResponse> RemoveFlowMediaStream(RemoveFlowMediaStreamRequest request,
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
            RemoveFlowMediaStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Media Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveFlowMediaStreamResponse"/> of <see cref="RemoveFlowMediaStreamError"/> instance.</returns>
    /// <remarks>
    /// Removes a media stream from a flow. This action is only available if the media stream is not associated with a source or output.
    /// </remarks>
    public Task<ApiResult<RemoveFlowMediaStreamResponse, RemoveFlowMediaStreamError>> RemoveFlowMediaStreamAsResult(RemoveFlowMediaStreamRequest request,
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
            RemoveFlowMediaStreamError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveFlowOutputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes an output from an existing flow. This request can be made only on an output that does not have an entitlement associated with it. If the output has an entitlement, you must revoke the entitlement instead. When an entitlement is revoked from a flow, the service automatically removes the associated output.
    /// </remarks>
    public Task<RemoveFlowOutputResponse> RemoveFlowOutput(RemoveFlowOutputRequest request,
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
            RemoveFlowOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveFlowOutputResponse"/> of <see cref="RemoveFlowOutputError"/> instance.</returns>
    /// <remarks>
    /// Removes an output from an existing flow. This request can be made only on an output that does not have an entitlement associated with it. If the output has an entitlement, you must revoke the entitlement instead. When an entitlement is revoked from a flow, the service automatically removes the associated output.
    /// </remarks>
    public Task<ApiResult<RemoveFlowOutputResponse, RemoveFlowOutputError>> RemoveFlowOutputAsResult(RemoveFlowOutputRequest request,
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
            RemoveFlowOutputError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveFlowSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a source from an existing flow. This request can be made only if there is more than one source on the flow.
    /// </remarks>
    public Task<RemoveFlowSourceResponse> RemoveFlowSource(RemoveFlowSourceRequest request,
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
            RemoveFlowSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveFlowSourceResponse"/> of <see cref="RemoveFlowSourceError"/> instance.</returns>
    /// <remarks>
    /// Removes a source from an existing flow. This request can be made only if there is more than one source on the flow.
    /// </remarks>
    public Task<ApiResult<RemoveFlowSourceResponse, RemoveFlowSourceError>> RemoveFlowSourceAsResult(RemoveFlowSourceRequest request,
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
            RemoveFlowSourceError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveFlowVpcInterfaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a VPC Interface from an existing flow. This request can be made only on a VPC interface that does not have a Source or Output associated with it. If the VPC interface is referenced by a Source or Output, you must first delete or update the Source or Output to no longer reference the VPC interface.
    /// </remarks>
    public Task<RemoveFlowVpcInterfaceResponse> RemoveFlowVpcInterface(RemoveFlowVpcInterfaceRequest request,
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
            RemoveFlowVpcInterfaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Flow Vpc Interface
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveFlowVpcInterfaceResponse"/> of <see cref="RemoveFlowVpcInterfaceError"/> instance.</returns>
    /// <remarks>
    /// Removes a VPC Interface from an existing flow. This request can be made only on a VPC interface that does not have a Source or Output associated with it. If the VPC interface is referenced by a Source or Output, you must first delete or update the Source or Output to no longer reference the VPC interface.
    /// </remarks>
    public Task<ApiResult<RemoveFlowVpcInterfaceResponse, RemoveFlowVpcInterfaceError>> RemoveFlowVpcInterfaceAsResult(RemoveFlowVpcInterfaceRequest request,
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
            RemoveFlowVpcInterfaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke Flow Entitlement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RevokeFlowEntitlementResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeFlowEntitlement2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revokes an entitlement from a flow. Once an entitlement is revoked, the content becomes unavailable to the subscriber and the associated output is removed.
    /// </remarks>
    public Task<RevokeFlowEntitlementResponse> RevokeFlowEntitlement2(RevokeFlowEntitlement2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/entitlements/{EntitlementArn}"),
            [
                new TemplateParam("EntitlementArn", request.EntitlementArn),
                new TemplateParam("FlowArn", request.FlowArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RevokeFlowEntitlementResponse>(),
            RevokeFlowEntitlement2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke Flow Entitlement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RevokeFlowEntitlementResponse"/> of <see cref="RevokeFlowEntitlement2Error"/> instance.</returns>
    /// <remarks>
    /// Revokes an entitlement from a flow. Once an entitlement is revoked, the content becomes unavailable to the subscriber and the associated output is removed.
    /// </remarks>
    public Task<ApiResult<RevokeFlowEntitlementResponse, RevokeFlowEntitlement2Error>> RevokeFlowEntitlement2AsResult(RevokeFlowEntitlement2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/entitlements/{EntitlementArn}"),
            [
                new TemplateParam("EntitlementArn", request.EntitlementArn),
                new TemplateParam("FlowArn", request.FlowArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RevokeFlowEntitlementResponse>(),
            RevokeFlowEntitlement2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a flow.
    /// </remarks>
    public Task<StartFlowResponse> StartFlow(StartFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/start/{FlowArn}"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StartFlowResponse>(),
            StartFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartFlowResponse"/> of <see cref="StartFlowError"/> instance.</returns>
    /// <remarks>
    /// Starts a flow.
    /// </remarks>
    public Task<ApiResult<StartFlowResponse, StartFlowError>> StartFlowAsResult(StartFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/start/{FlowArn}"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StartFlowResponse>(),
            StartFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a flow.
    /// </remarks>
    public Task<StopFlowResponse> StopFlow(StopFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/stop/{FlowArn}"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StopFlowResponse>(),
            StopFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StopFlowResponse"/> of <see cref="StopFlowError"/> instance.</returns>
    /// <remarks>
    /// Stops a flow.
    /// </remarks>
    public Task<ApiResult<StopFlowResponse, StopFlowError>> StopFlowAsResult(StopFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/stop/{FlowArn}"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StopFlowResponse>(),
            StopFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFlowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing flow. Because UpdateFlowSources and UpdateFlow are separate operations, you can't change both the source type AND the flow size in a single request. If you have a MEDIUM flow and you want to change the flow source to NDI®: First, use the UpdateFlow operation to upgrade the flow size to LARGE. After that, you can then use the UpdateFlowSource operation to configure the NDI source. If you're switching from an NDI source to a transport stream (TS) source and want to downgrade the flow size: First, use the UpdateFlowSource operation to change the flow source type. After that, you can then use the UpdateFlow operation to downgrade the flow size to MEDIUM.
    /// </remarks>
    public Task<UpdateFlowResponse> UpdateFlow(UpdateFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFlowResponse>(),
            UpdateFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateFlowResponse"/> of <see cref="UpdateFlowError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing flow. Because UpdateFlowSources and UpdateFlow are separate operations, you can't change both the source type AND the flow size in a single request. If you have a MEDIUM flow and you want to change the flow source to NDI®: First, use the UpdateFlow operation to upgrade the flow size to LARGE. After that, you can then use the UpdateFlowSource operation to configure the NDI source. If you're switching from an NDI source to a transport stream (TS) source and want to downgrade the flow size: First, use the UpdateFlowSource operation to change the flow source type. After that, you can then use the UpdateFlow operation to downgrade the flow size to MEDIUM.
    /// </remarks>
    public Task<ApiResult<UpdateFlowResponse, UpdateFlowError>> UpdateFlowAsResult(UpdateFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}"),
            [new TemplateParam("FlowArn", request.FlowArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFlowResponse>(),
            UpdateFlowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Entitlement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateFlowEntitlementResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFlowEntitlement2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an entitlement. You can change an entitlement's description, subscribers, and encryption. If you change the subscribers, the service will remove the outputs that are are used by the subscribers that are removed.
    /// </remarks>
    public Task<UpdateFlowEntitlementResponse> UpdateFlowEntitlement2(UpdateFlowEntitlement2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/flows/{FlowArn}/entitlements/{EntitlementArn}"),
            [
                new TemplateParam("EntitlementArn", request.EntitlementArn),
                new TemplateParam("FlowArn", request.FlowArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFlowEntitlementResponse>(),
            UpdateFlowEntitlement2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Entitlement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateFlowEntitlementResponse"/> of <see cref="UpdateFlowEntitlement2Error"/> instance.</returns>
    /// <remarks>
    /// Updates an entitlement. You can change an entitlement's description, subscribers, and encryption. If you change the subscribers, the service will remove the outputs that are are used by the subscribers that are removed.
    /// </remarks>
    public Task<ApiResult<UpdateFlowEntitlementResponse, UpdateFlowEntitlement2Error>> UpdateFlowEntitlement2AsResult(UpdateFlowEntitlement2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/flows/{FlowArn}/entitlements/{EntitlementArn}"),
            [
                new TemplateParam("EntitlementArn", request.EntitlementArn),
                new TemplateParam("FlowArn", request.FlowArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFlowEntitlementResponse>(),
            UpdateFlowEntitlement2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFlowMediaStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing media stream.
    /// </remarks>
    public Task<UpdateFlowMediaStreamResponse> UpdateFlowMediaStream(UpdateFlowMediaStreamRequest request,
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
            UpdateFlowMediaStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Media Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateFlowMediaStreamResponse"/> of <see cref="UpdateFlowMediaStreamError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing media stream.
    /// </remarks>
    public Task<ApiResult<UpdateFlowMediaStreamResponse, UpdateFlowMediaStreamError>> UpdateFlowMediaStreamAsResult(UpdateFlowMediaStreamRequest request,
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
            UpdateFlowMediaStreamError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFlowOutputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing flow output.
    /// </remarks>
    public Task<UpdateFlowOutputResponse> UpdateFlowOutput(UpdateFlowOutputRequest request,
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
            UpdateFlowOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateFlowOutputResponse"/> of <see cref="UpdateFlowOutputError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing flow output.
    /// </remarks>
    public Task<ApiResult<UpdateFlowOutputResponse, UpdateFlowOutputError>> UpdateFlowOutputAsResult(UpdateFlowOutputRequest request,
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
            UpdateFlowOutputError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFlowSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the source of a flow. Because UpdateFlowSources and UpdateFlow are separate operations, you can't change both the source type AND the flow size in a single request. If you have a MEDIUM flow and you want to change the flow source to NDI®: First, use the UpdateFlow operation to upgrade the flow size to LARGE. After that, you can then use the UpdateFlowSource operation to configure the NDI source. If you're switching from an NDI source to a transport stream (TS) source and want to downgrade the flow size: First, use the UpdateFlowSource operation to change the flow source type. After that, you can then use the UpdateFlow operation to downgrade the flow size to MEDIUM.
    /// </remarks>
    public Task<UpdateFlowSourceResponse> UpdateFlowSource(UpdateFlowSourceRequest request,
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
            UpdateFlowSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateFlowSourceResponse"/> of <see cref="UpdateFlowSourceError"/> instance.</returns>
    /// <remarks>
    /// Updates the source of a flow. Because UpdateFlowSources and UpdateFlow are separate operations, you can't change both the source type AND the flow size in a single request. If you have a MEDIUM flow and you want to change the flow source to NDI®: First, use the UpdateFlow operation to upgrade the flow size to LARGE. After that, you can then use the UpdateFlowSource operation to configure the NDI source. If you're switching from an NDI source to a transport stream (TS) source and want to downgrade the flow size: First, use the UpdateFlowSource operation to change the flow source type. After that, you can then use the UpdateFlow operation to downgrade the flow size to MEDIUM.
    /// </remarks>
    public Task<ApiResult<UpdateFlowSourceResponse, UpdateFlowSourceError>> UpdateFlowSourceAsResult(UpdateFlowSourceRequest request,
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
            UpdateFlowSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
