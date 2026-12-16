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
using AmazonMediaconnect.Requests.Entitlements;

namespace AmazonMediaconnect.Api;

public sealed class Entitlements
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Entitlements(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Grant Flow Entitlements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GrantFlowEntitlementsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GrantFlowEntitlementsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Grants entitlements to an existing flow.
    /// </remarks>
    public Task<GrantFlowEntitlementsResponse> GrantFlowEntitlements(GrantFlowEntitlementsRequest request,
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
            GrantFlowEntitlementsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Grant Flow Entitlements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GrantFlowEntitlementsResponse"/> of <see cref="GrantFlowEntitlementsError"/> instance.</returns>
    /// <remarks>
    /// Grants entitlements to an existing flow.
    /// </remarks>
    public Task<ApiResult<GrantFlowEntitlementsResponse, GrantFlowEntitlementsError>> GrantFlowEntitlementsAsResult(GrantFlowEntitlementsRequest request,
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
            GrantFlowEntitlementsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Entitlements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEntitlementsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEntitlementsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays a list of all entitlements that have been granted to this account. This request returns 20 results per page.
    /// </remarks>
    public Task<ListEntitlementsResponse> ListEntitlements(ListEntitlementsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/entitlements"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEntitlementsResponse>(),
            ListEntitlementsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Entitlements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListEntitlementsResponse"/> of <see cref="ListEntitlementsError"/> instance.</returns>
    /// <remarks>
    /// Displays a list of all entitlements that have been granted to this account. This request returns 20 results per page.
    /// </remarks>
    public Task<ApiResult<ListEntitlementsResponse, ListEntitlementsError>> ListEntitlementsAsResult(ListEntitlementsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/entitlements"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEntitlementsResponse>(),
            ListEntitlementsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeFlowEntitlementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revokes an entitlement from a flow. Once an entitlement is revoked, the content becomes unavailable to the subscriber and the associated output is removed.
    /// </remarks>
    public Task<RevokeFlowEntitlementResponse> RevokeFlowEntitlement(RevokeFlowEntitlementRequest request,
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
            RevokeFlowEntitlementError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke Flow Entitlement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RevokeFlowEntitlementResponse"/> of <see cref="RevokeFlowEntitlementError"/> instance.</returns>
    /// <remarks>
    /// Revokes an entitlement from a flow. Once an entitlement is revoked, the content becomes unavailable to the subscriber and the associated output is removed.
    /// </remarks>
    public Task<ApiResult<RevokeFlowEntitlementResponse, RevokeFlowEntitlementError>> RevokeFlowEntitlementAsResult(RevokeFlowEntitlementRequest request,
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
            RevokeFlowEntitlementError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFlowEntitlementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an entitlement. You can change an entitlement's description, subscribers, and encryption. If you change the subscribers, the service will remove the outputs that are are used by the subscribers that are removed.
    /// </remarks>
    public Task<UpdateFlowEntitlementResponse> UpdateFlowEntitlement(UpdateFlowEntitlementRequest request,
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
            UpdateFlowEntitlementError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Flow Entitlement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateFlowEntitlementResponse"/> of <see cref="UpdateFlowEntitlementError"/> instance.</returns>
    /// <remarks>
    /// Updates an entitlement. You can change an entitlement's description, subscribers, and encryption. If you change the subscribers, the service will remove the outputs that are are used by the subscribers that are removed.
    /// </remarks>
    public Task<ApiResult<UpdateFlowEntitlementResponse, UpdateFlowEntitlementError>> UpdateFlowEntitlementAsResult(UpdateFlowEntitlementRequest request,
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
            UpdateFlowEntitlementError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
