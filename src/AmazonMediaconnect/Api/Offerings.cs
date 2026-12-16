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
using AmazonMediaconnect.Requests.Offerings;

namespace AmazonMediaconnect.Api;

public sealed class Offerings
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Offerings(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Offering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeOfferingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeOfferingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays the details of an offering. The response includes the offering description, duration, outbound bandwidth, price, and Amazon Resource Name (ARN).
    /// </remarks>
    public Task<DescribeOfferingResponse> DescribeOffering(DescribeOfferingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/offerings/{OfferingArn}"),
            [new TemplateParam("OfferingArn", request.OfferingArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeOfferingResponse>(),
            DescribeOfferingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Offering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeOfferingResponse"/> of <see cref="DescribeOfferingError"/> instance.</returns>
    /// <remarks>
    /// Displays the details of an offering. The response includes the offering description, duration, outbound bandwidth, price, and Amazon Resource Name (ARN).
    /// </remarks>
    public Task<ApiResult<DescribeOfferingResponse, DescribeOfferingError>> DescribeOfferingAsResult(DescribeOfferingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/offerings/{OfferingArn}"),
            [new TemplateParam("OfferingArn", request.OfferingArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeOfferingResponse>(),
            DescribeOfferingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Offerings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListOfferingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOfferingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays a list of all offerings that are available to this account in the current Amazon Web Services Region. If you have an active reservation (which means you've purchased an offering that has already started and hasn't expired yet), your account isn't eligible for other offerings.
    /// </remarks>
    public Task<ListOfferingsResponse> ListOfferings(ListOfferingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/offerings"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListOfferingsResponse>(),
            ListOfferingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Offerings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListOfferingsResponse"/> of <see cref="ListOfferingsError"/> instance.</returns>
    /// <remarks>
    /// Displays a list of all offerings that are available to this account in the current Amazon Web Services Region. If you have an active reservation (which means you've purchased an offering that has already started and hasn't expired yet), your account isn't eligible for other offerings.
    /// </remarks>
    public Task<ApiResult<ListOfferingsResponse, ListOfferingsError>> ListOfferingsAsResult(ListOfferingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/offerings"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListOfferingsResponse>(),
            ListOfferingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Purchase Offering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PurchaseOfferingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PurchaseOfferingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submits a request to purchase an offering. If you already have an active reservation, you can't purchase another offering.
    /// </remarks>
    public Task<PurchaseOfferingResponse> PurchaseOffering(PurchaseOfferingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/offerings/{OfferingArn}"),
            [new TemplateParam("OfferingArn", request.OfferingArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PurchaseOfferingResponse>(),
            PurchaseOfferingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Purchase Offering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PurchaseOfferingResponse"/> of <see cref="PurchaseOfferingError"/> instance.</returns>
    /// <remarks>
    /// Submits a request to purchase an offering. If you already have an active reservation, you can't purchase another offering.
    /// </remarks>
    public Task<ApiResult<PurchaseOfferingResponse, PurchaseOfferingError>> PurchaseOfferingAsResult(PurchaseOfferingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/offerings/{OfferingArn}"),
            [new TemplateParam("OfferingArn", request.OfferingArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PurchaseOfferingResponse>(),
            PurchaseOfferingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
