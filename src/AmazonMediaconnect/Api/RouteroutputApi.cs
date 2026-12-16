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
using AmazonMediaconnect.Requests.RouteroutputApi;

namespace AmazonMediaconnect.Api;

public sealed class RouteroutputApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RouteroutputApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetRouterOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetRouterOutput2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about multiple router outputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<BatchGetRouterOutputResponse> BatchGetRouterOutput2(BatchGetRouterOutput2Request request,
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
            BatchGetRouterOutput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetRouterOutputResponse"/> of <see cref="BatchGetRouterOutput2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about multiple router outputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<BatchGetRouterOutputResponse, BatchGetRouterOutput2Error>> BatchGetRouterOutput2AsResult(BatchGetRouterOutput2Request request,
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
            BatchGetRouterOutput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRouterOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRouterOutputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<CreateRouterOutputResponse> CreateRouterOutput(CreateRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerOutput"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRouterOutputResponse>(),
            CreateRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRouterOutputResponse"/> of <see cref="CreateRouterOutputError"/> instance.</returns>
    /// <remarks>
    /// Creates a new router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<CreateRouterOutputResponse, CreateRouterOutputError>> CreateRouterOutputAsResult(CreateRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerOutput"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRouterOutputResponse>(),
            CreateRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteRouterOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRouterOutputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a router output from AWS Elemental MediaConnect.
    /// </remarks>
    public Task<DeleteRouterOutputResponse> DeleteRouterOutput(DeleteRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerOutput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRouterOutputResponse>(),
            DeleteRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteRouterOutputResponse"/> of <see cref="DeleteRouterOutputError"/> instance.</returns>
    /// <remarks>
    /// Deletes a router output from AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<DeleteRouterOutputResponse, DeleteRouterOutputError>> DeleteRouterOutputAsResult(DeleteRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerOutput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRouterOutputResponse>(),
            DeleteRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRouterOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRouterOutputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<GetRouterOutputResponse> GetRouterOutput(GetRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerOutput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouterOutputResponse>(),
            GetRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetRouterOutputResponse"/> of <see cref="GetRouterOutputError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a specific router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<GetRouterOutputResponse, GetRouterOutputError>> GetRouterOutputAsResult(GetRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerOutput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouterOutputResponse>(),
            GetRouterOutputError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListRouterOutputs2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of router outputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ListRouterOutputsResponse> ListRouterOutputs2(ListRouterOutputs2Request request,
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
            ListRouterOutputs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Router Outputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRouterOutputsResponse"/> of <see cref="ListRouterOutputs2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of router outputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<ListRouterOutputsResponse, ListRouterOutputs2Error>> ListRouterOutputs2AsResult(ListRouterOutputs2Request request,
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
            ListRouterOutputs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restart Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RestartRouterOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RestartRouterOutputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Restarts a router output. This operation can be used to recover from errors or refresh the output state.
    /// </remarks>
    public Task<RestartRouterOutputResponse> RestartRouterOutput(RestartRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerOutput/restart/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<RestartRouterOutputResponse>(),
            RestartRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restart Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RestartRouterOutputResponse"/> of <see cref="RestartRouterOutputError"/> instance.</returns>
    /// <remarks>
    /// Restarts a router output. This operation can be used to recover from errors or refresh the output state.
    /// </remarks>
    public Task<ApiResult<RestartRouterOutputResponse, RestartRouterOutputError>> RestartRouterOutputAsResult(RestartRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerOutput/restart/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<RestartRouterOutputResponse>(),
            RestartRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartRouterOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartRouterOutputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<StartRouterOutputResponse> StartRouterOutput(StartRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerOutput/start/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StartRouterOutputResponse>(),
            StartRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartRouterOutputResponse"/> of <see cref="StartRouterOutputError"/> instance.</returns>
    /// <remarks>
    /// Starts a router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<StartRouterOutputResponse, StartRouterOutputError>> StartRouterOutputAsResult(StartRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerOutput/start/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StartRouterOutputResponse>(),
            StartRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopRouterOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopRouterOutputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<StopRouterOutputResponse> StopRouterOutput(StopRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerOutput/stop/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StopRouterOutputResponse>(),
            StopRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StopRouterOutputResponse"/> of <see cref="StopRouterOutputError"/> instance.</returns>
    /// <remarks>
    /// Stops a router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<StopRouterOutputResponse, StopRouterOutputError>> StopRouterOutputAsResult(StopRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerOutput/stop/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StopRouterOutputResponse>(),
            StopRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Take Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TakeRouterInputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TakeRouterInputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a router input with a router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<TakeRouterInputResponse> TakeRouterInput(TakeRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerOutput/takeRouterInput/{RouterOutputArn}"),
            [new TemplateParam("RouterOutputArn", request.RouterOutputArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TakeRouterInputResponse>(),
            TakeRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Take Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TakeRouterInputResponse"/> of <see cref="TakeRouterInputError"/> instance.</returns>
    /// <remarks>
    /// Associates a router input with a router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<TakeRouterInputResponse, TakeRouterInputError>> TakeRouterInputAsResult(TakeRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerOutput/takeRouterInput/{RouterOutputArn}"),
            [new TemplateParam("RouterOutputArn", request.RouterOutputArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TakeRouterInputResponse>(),
            TakeRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRouterOutputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRouterOutputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration of an existing router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<UpdateRouterOutputResponse> UpdateRouterOutput(UpdateRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerOutput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRouterOutputResponse>(),
            UpdateRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Router Output
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateRouterOutputResponse"/> of <see cref="UpdateRouterOutputError"/> instance.</returns>
    /// <remarks>
    /// Updates the configuration of an existing router output in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<UpdateRouterOutputResponse, UpdateRouterOutputError>> UpdateRouterOutputAsResult(UpdateRouterOutputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerOutput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRouterOutputResponse>(),
            UpdateRouterOutputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
