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
using AmazonMediaconnect.Requests.RouterinputApi;

namespace AmazonMediaconnect.Api;

public sealed class RouterinputApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RouterinputApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetRouterInputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetRouterInput2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about multiple router inputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<BatchGetRouterInputResponse> BatchGetRouterInput2(BatchGetRouterInput2Request request,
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
            BatchGetRouterInput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetRouterInputResponse"/> of <see cref="BatchGetRouterInput2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about multiple router inputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<BatchGetRouterInputResponse, BatchGetRouterInput2Error>> BatchGetRouterInput2AsResult(BatchGetRouterInput2Request request,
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
            BatchGetRouterInput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRouterInputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRouterInputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<CreateRouterInputResponse> CreateRouterInput(CreateRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerInput"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRouterInputResponse>(),
            CreateRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRouterInputResponse"/> of <see cref="CreateRouterInputError"/> instance.</returns>
    /// <remarks>
    /// Creates a new router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<CreateRouterInputResponse, CreateRouterInputError>> CreateRouterInputAsResult(CreateRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerInput"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRouterInputResponse>(),
            CreateRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteRouterInputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRouterInputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a router input from AWS Elemental MediaConnect.
    /// </remarks>
    public Task<DeleteRouterInputResponse> DeleteRouterInput(DeleteRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerInput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRouterInputResponse>(),
            DeleteRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteRouterInputResponse"/> of <see cref="DeleteRouterInputError"/> instance.</returns>
    /// <remarks>
    /// Deletes a router input from AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<DeleteRouterInputResponse, DeleteRouterInputError>> DeleteRouterInputAsResult(DeleteRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerInput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRouterInputResponse>(),
            DeleteRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRouterInputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRouterInputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<GetRouterInputResponse> GetRouterInput(GetRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerInput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouterInputResponse>(),
            GetRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetRouterInputResponse"/> of <see cref="GetRouterInputError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a specific router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<GetRouterInputResponse, GetRouterInputError>> GetRouterInputAsResult(GetRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerInput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouterInputResponse>(),
            GetRouterInputError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListRouterInputs2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of router inputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ListRouterInputsResponse> ListRouterInputs2(ListRouterInputs2Request request,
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
            ListRouterInputs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Router Inputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRouterInputsResponse"/> of <see cref="ListRouterInputs2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of router inputs in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<ListRouterInputsResponse, ListRouterInputs2Error>> ListRouterInputs2AsResult(ListRouterInputs2Request request,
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
            ListRouterInputs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restart Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RestartRouterInputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RestartRouterInputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Restarts a router input. This operation can be used to recover from errors or refresh the input state.
    /// </remarks>
    public Task<RestartRouterInputResponse> RestartRouterInput(RestartRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerInput/restart/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<RestartRouterInputResponse>(),
            RestartRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restart Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RestartRouterInputResponse"/> of <see cref="RestartRouterInputError"/> instance.</returns>
    /// <remarks>
    /// Restarts a router input. This operation can be used to recover from errors or refresh the input state.
    /// </remarks>
    public Task<ApiResult<RestartRouterInputResponse, RestartRouterInputError>> RestartRouterInputAsResult(RestartRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerInput/restart/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<RestartRouterInputResponse>(),
            RestartRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartRouterInputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartRouterInputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<StartRouterInputResponse> StartRouterInput(StartRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerInput/start/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StartRouterInputResponse>(),
            StartRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartRouterInputResponse"/> of <see cref="StartRouterInputError"/> instance.</returns>
    /// <remarks>
    /// Starts a router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<StartRouterInputResponse, StartRouterInputError>> StartRouterInputAsResult(StartRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerInput/start/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StartRouterInputResponse>(),
            StartRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopRouterInputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopRouterInputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<StopRouterInputResponse> StopRouterInput(StopRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerInput/stop/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StopRouterInputResponse>(),
            StopRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StopRouterInputResponse"/> of <see cref="StopRouterInputError"/> instance.</returns>
    /// <remarks>
    /// Stops a router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<StopRouterInputResponse, StopRouterInputError>> StopRouterInputAsResult(StopRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerInput/stop/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StopRouterInputResponse>(),
            StopRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRouterInputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRouterInputError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration of an existing router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<UpdateRouterInputResponse> UpdateRouterInput(UpdateRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/routerInput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRouterInputResponse>(),
            UpdateRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Router Input
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateRouterInputResponse"/> of <see cref="UpdateRouterInputError"/> instance.</returns>
    /// <remarks>
    /// Updates the configuration of an existing router input in AWS Elemental MediaConnect.
    /// </remarks>
    public Task<ApiResult<UpdateRouterInputResponse, UpdateRouterInputError>> UpdateRouterInputAsResult(UpdateRouterInputRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/routerInput/{Arn}"),
            [new TemplateParam("Arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRouterInputResponse>(),
            UpdateRouterInputError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
