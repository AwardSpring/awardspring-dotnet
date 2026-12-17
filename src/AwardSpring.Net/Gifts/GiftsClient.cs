using AwardSpring.Net.Core;
using global::System.Text.Json;

namespace AwardSpring.Net;

public partial class GiftsClient : IGiftsClient
{
    private readonly RawClient _client;

    internal GiftsClient(RawClient client)
    {
        _client = client;
    }

    /// <summary>
    /// Returns one page at a time. Without filters the list covers the whole
    /// institution. Narrow it with `donor_id` (a donor's stored ID) to scope to a single donor, `type` to
    /// return only gifts or only pledges, and `q` to search the subject and description, the donor's
    /// name, organization or email, and the fund's name. `donor_id` takes any donor
    /// `GET /api/v1/donors/{id}` returns, an archived one included. Each gift carries `donor_name`, the
    /// donor's name: an organization's name, or a person's first and last name.
    ///
    ///
    /// Narrow it to one fund with `fund_id`, the fund's identifier as the funds list and each gift's
    /// `fund_id` carry it, not case sensitive: only the gifts and pledges recorded to that fund are listed, never
    /// one that merely mentions the fund in its subject or donor, and a fund that is not one of this institution's
    /// returns `404 fund_not_found`. Narrow it to dates with `start_date` and `end_date`, each written
    /// `yyyy-MM-dd` and read as a day on the institution's own clock, both days included; a day written another
    /// way, or an `end_date` before `start_date`, returns `400 validation_failed` naming the parameter.
    /// Narrow it to amounts with `min_amount` and `max_amount`, both included; a gift or pledge with no
    /// amount is left out, and a `max_amount` below `min_amount` returns `400 validation_failed`.
    ///
    ///
    /// With no `sort`, gifts are listed in the order they were recorded, earliest recorded first.
    /// Sort by gift `date` with `sort`: `date_desc` lists the newest gift date first and
    /// `date_asc` the oldest first. Gifts that share a date keep the same order from one page
    /// to the next: the most recently recorded first for `date_desc`, the earliest recorded first
    /// for `date_asc`.
    ///
    /// `sort`, `donor_id`, `campaign_id`, `fund_id`, `start_date`, `end_date`, `min_amount`,
    /// `max_amount`, `custom_field`, `custom_field_value`, `type` and `q` work together. Send the same ones on every
    /// page: a cursor sent with a different value for any of them returns
    /// `400 invalid_cursor`. `campaign_id` lists only the gifts and pledges recorded to that campaign, and returns
    /// `404 campaign_not_found` when it is not one of this institution's campaigns. `include_custom_fields=true` adds `custom_fields` to every gift and pledge: each of the institution's gift
    /// custom fields that applies to the record, with the record's answer or no value. `custom_field` with `custom_field_value` lists only
    /// the gifts and pledges whose answer to that field matches, ignoring case; a name that is not exactly one gift custom field, or one sent without the
    /// other, returns `400 validation_failed` naming the parameter. An unknown `sort` returns `400 validation_failed` with
    /// `param` set to `sort`.
    ///
    ///
    /// To keep a copy in sync, send `changed_since`, a time in UTC epoch seconds. The list then holds
    /// only the gifts and pledges that changed at or after that time, in the order they changed, oldest
    /// change first, by `last_changed_at`. A gift or pledge removed since that time is listed too, at
    /// the time it was removed, with only `object`, `id`, `deleted: true` and
    /// `removed_at`. A list narrowed by `donor_id` lists that donor's removed gifts and pledges. A
    /// removed gift keeps no type, so a list narrowed by `type` leaves removals out: keep one sync
    /// without `type` to learn of them. A gift or pledge that moved to another donor, or switched between
    /// gift and pledge, is listed the same way in a list narrowed by the `donor_id` or `type` it
    /// left, at the time it changed, unless it matches that list again by then; it stays live in every other
    /// list, and a list with neither filter never lists it removed. Every page carries `complete_up_to`, the same on every
    /// page of one walk; start the next sync from it. A gift may appear in two syncs in a row, but none is
    /// missed.
    ///
    /// `changed_since` works with `donor_id` and `type`. With `sort`, `q`, `campaign_id`, `custom_field`,
    /// `fund_id`, `start_date`, `end_date`, `min_amount` or `max_amount` it
    /// returns `400 validation_failed` with `param` naming the parameter it cannot be combined
    /// with. A time in the future, or anything but a whole number of seconds, returns
    /// `400 validation_failed` with `param` set to `changed_since`. A cursor sent with a
    /// different `changed_since` returns `400 invalid_cursor`.
    ///
    ///
    /// Assistant capability: `springiq_list_gifts`. Required permission: Donors (applies when called on behalf of a signed-in person).
    /// </summary>
    private WithRawResponseTask<GiftV1ListResponse> ListInternalAsync(
        ListGiftsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<GiftV1ListResponse>(
            ListInternalAsyncCore(request, options, cancellationToken)
        );
    }

    private async Task<WithRawResponse<GiftV1ListResponse>> ListInternalAsyncCore(
        ListGiftsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new AwardSpring.Net.Core.QueryStringBuilder.Builder(capacity: 18)
            .Add("donor_id", request.DonorId)
            .Add("campaign_id", request.CampaignId)
            .Add("fund_id", request.FundId)
            .Add("start_date", request.StartDate)
            .Add("end_date", request.EndDate)
            .Add("min_amount", request.MinAmount)
            .Add("max_amount", request.MaxAmount)
            .Add("include_custom_fields", request.IncludeCustomFields)
            .Add("custom_field", request.CustomField)
            .Add("custom_field_value", request.CustomFieldValue)
            .Add("type", request.Type)
            .Add("q", request.Q)
            .Add("sort", request.Sort)
            .Add("changed_since", request.ChangedSince)
            .Add("limit", request.Limit)
            .Add("starting_after", request.StartingAfter)
            .Add("ending_before", request.EndingBefore)
            .Add("include", request.Include)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new AwardSpring.Net.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Get,
                    Path = "api/v1/gifts",
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<GiftV1ListResponse>(responseBody)!;
                return new WithRawResponse<GiftV1ListResponse>()
                {
                    Data = responseData,
                    RawResponse = new AwardSpring.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new AwardspringApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new AwardSpring.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 400:
                        throw new BadRequestError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 401:
                        throw new UnauthorizedError(
                            JsonUtils.Deserialize<string>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 404:
                        throw new NotFoundError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 429:
                        throw new TooManyRequestsError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new AwardspringApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new AwardSpring.Net.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    private async Task<WithRawResponse<GiftV1>> CreateAsyncCore(
        CreateGiftV1Request request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new AwardSpring.Net.Core.QueryStringBuilder.Builder(capacity: 0)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new AwardSpring.Net.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Post,
                    Path = "api/v1/gifts",
                    Body = request,
                    QueryString = _queryString,
                    Headers = _headers,
                    ContentType = "application/json",
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<GiftV1>(responseBody)!;
                return new WithRawResponse<GiftV1>()
                {
                    Data = responseData,
                    RawResponse = new AwardSpring.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new AwardspringApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new AwardSpring.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 400:
                        throw new BadRequestError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 401:
                        throw new UnauthorizedError(
                            JsonUtils.Deserialize<string>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 403:
                        throw new ForbiddenError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 404:
                        throw new NotFoundError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 409:
                        throw new ConflictError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 429:
                        throw new TooManyRequestsError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new AwardspringApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new AwardSpring.Net.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    private async Task<WithRawResponse<GiftV1>> GetAsyncCore(
        GetGiftsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new AwardSpring.Net.Core.QueryStringBuilder.Builder(capacity: 0)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new AwardSpring.Net.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Get,
                    Path = string.Format(
                        "api/v1/gifts/{0}",
                        ValueConvert.ToPathParameterString(request.Id)
                    ),
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<GiftV1>(responseBody)!;
                return new WithRawResponse<GiftV1>()
                {
                    Data = responseData,
                    RawResponse = new AwardSpring.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new AwardspringApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new AwardSpring.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 401:
                        throw new UnauthorizedError(
                            JsonUtils.Deserialize<string>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 404:
                        throw new NotFoundError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 429:
                        throw new TooManyRequestsError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new AwardspringApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new AwardSpring.Net.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    private async Task<WithRawResponse<GiftV1>> UpdateAsyncCore(
        UpdateGiftV1Request request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new AwardSpring.Net.Core.QueryStringBuilder.Builder(capacity: 0)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new AwardSpring.Net.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethodExtensions.Patch,
                    Path = string.Format(
                        "api/v1/gifts/{0}",
                        ValueConvert.ToPathParameterString(request.Id)
                    ),
                    Body = request,
                    QueryString = _queryString,
                    Headers = _headers,
                    ContentType = "application/json",
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<GiftV1>(responseBody)!;
                return new WithRawResponse<GiftV1>()
                {
                    Data = responseData,
                    RawResponse = new AwardSpring.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new AwardspringApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new AwardSpring.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 400:
                        throw new BadRequestError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 401:
                        throw new UnauthorizedError(
                            JsonUtils.Deserialize<string>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 403:
                        throw new ForbiddenError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 404:
                        throw new NotFoundError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 409:
                        throw new ConflictError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 429:
                        throw new TooManyRequestsError(
                            JsonUtils.Deserialize<V1ErrorEnvelope>(responseBody),
                            rawResponse: new AwardSpring.Net.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new AwardspringApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new AwardSpring.Net.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    /// <summary>
    /// Returns one page at a time. Without filters the list covers the whole
    /// institution. Narrow it with `donor_id` (a donor's stored ID) to scope to a single donor, `type` to
    /// return only gifts or only pledges, and `q` to search the subject and description, the donor's
    /// name, organization or email, and the fund's name. `donor_id` takes any donor
    /// `GET /api/v1/donors/{id}` returns, an archived one included. Each gift carries `donor_name`, the
    /// donor's name: an organization's name, or a person's first and last name.
    ///
    ///
    /// Narrow it to one fund with `fund_id`, the fund's identifier as the funds list and each gift's
    /// `fund_id` carry it, not case sensitive: only the gifts and pledges recorded to that fund are listed, never
    /// one that merely mentions the fund in its subject or donor, and a fund that is not one of this institution's
    /// returns `404 fund_not_found`. Narrow it to dates with `start_date` and `end_date`, each written
    /// `yyyy-MM-dd` and read as a day on the institution's own clock, both days included; a day written another
    /// way, or an `end_date` before `start_date`, returns `400 validation_failed` naming the parameter.
    /// Narrow it to amounts with `min_amount` and `max_amount`, both included; a gift or pledge with no
    /// amount is left out, and a `max_amount` below `min_amount` returns `400 validation_failed`.
    ///
    ///
    /// With no `sort`, gifts are listed in the order they were recorded, earliest recorded first.
    /// Sort by gift `date` with `sort`: `date_desc` lists the newest gift date first and
    /// `date_asc` the oldest first. Gifts that share a date keep the same order from one page
    /// to the next: the most recently recorded first for `date_desc`, the earliest recorded first
    /// for `date_asc`.
    ///
    /// `sort`, `donor_id`, `campaign_id`, `fund_id`, `start_date`, `end_date`, `min_amount`,
    /// `max_amount`, `custom_field`, `custom_field_value`, `type` and `q` work together. Send the same ones on every
    /// page: a cursor sent with a different value for any of them returns
    /// `400 invalid_cursor`. `campaign_id` lists only the gifts and pledges recorded to that campaign, and returns
    /// `404 campaign_not_found` when it is not one of this institution's campaigns. `include_custom_fields=true` adds `custom_fields` to every gift and pledge: each of the institution's gift
    /// custom fields that applies to the record, with the record's answer or no value. `custom_field` with `custom_field_value` lists only
    /// the gifts and pledges whose answer to that field matches, ignoring case; a name that is not exactly one gift custom field, or one sent without the
    /// other, returns `400 validation_failed` naming the parameter. An unknown `sort` returns `400 validation_failed` with
    /// `param` set to `sort`.
    ///
    ///
    /// To keep a copy in sync, send `changed_since`, a time in UTC epoch seconds. The list then holds
    /// only the gifts and pledges that changed at or after that time, in the order they changed, oldest
    /// change first, by `last_changed_at`. A gift or pledge removed since that time is listed too, at
    /// the time it was removed, with only `object`, `id`, `deleted: true` and
    /// `removed_at`. A list narrowed by `donor_id` lists that donor's removed gifts and pledges. A
    /// removed gift keeps no type, so a list narrowed by `type` leaves removals out: keep one sync
    /// without `type` to learn of them. A gift or pledge that moved to another donor, or switched between
    /// gift and pledge, is listed the same way in a list narrowed by the `donor_id` or `type` it
    /// left, at the time it changed, unless it matches that list again by then; it stays live in every other
    /// list, and a list with neither filter never lists it removed. Every page carries `complete_up_to`, the same on every
    /// page of one walk; start the next sync from it. A gift may appear in two syncs in a row, but none is
    /// missed.
    ///
    /// `changed_since` works with `donor_id` and `type`. With `sort`, `q`, `campaign_id`, `custom_field`,
    /// `fund_id`, `start_date`, `end_date`, `min_amount` or `max_amount` it
    /// returns `400 validation_failed` with `param` naming the parameter it cannot be combined
    /// with. A time in the future, or anything but a whole number of seconds, returns
    /// `400 validation_failed` with `param` set to `changed_since`. A cursor sent with a
    /// different `changed_since` returns `400 invalid_cursor`.
    ///
    ///
    /// Assistant capability: `springiq_list_gifts`. Required permission: Donors (applies when called on behalf of a signed-in person).
    /// </summary>
    /// <example><code>
    /// await client.Gifts.ListAsync(new ListGiftsRequest());
    /// </code></example>
    public async Task<Pager<GiftV1>> ListAsync(
        ListGiftsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        if (request is not null)
        {
            request = request with { };
        }
        var pager = await CursorPager<
            ListGiftsRequest,
            RequestOptions?,
            GiftV1ListResponse,
            string?,
            GiftV1
        >
            .CreateInstanceAsync(
                request,
                options,
                async (request, options, cancellationToken) =>
                    await ListInternalAsync(request, options, cancellationToken).WithRawResponse(),
                (request, cursor) =>
                {
                    request.StartingAfter = cursor;
                },
                response => response.NextCursor,
                response => response.Data?.ToList(),
                cancellationToken
            )
            .ConfigureAwait(false);
        return pager;
    }

    /// <summary>
    /// Gifts may also carry soft credits, which acknowledge someone other than the giver.
    /// Send `dry_run` to validate the request without saving it, and an
    /// `Idempotency-Key` header so a retry cannot record the same gift twice.
    /// </summary>
    /// <example><code>
    /// await client.Gifts.CreateAsync(new CreateGiftV1Request());
    /// </code></example>
    public WithRawResponseTask<GiftV1> CreateAsync(
        CreateGiftV1Request request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<GiftV1>(
            CreateAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Fetches one gift or pledge by its `id` from the gifts list, with the same fields and values
    /// the list returns for it. Returns `404 gift_not_found`, naming `id` in `param`, when
    /// no gift or pledge with that ID belongs to this institution, including when the ID belongs to
    /// another kind of logged activity such as an email or a meeting.
    /// </summary>
    /// <example><code>
    /// await client.Gifts.GetAsync(new GetGiftsRequest { Id = "id" });
    /// </code></example>
    public WithRawResponseTask<GiftV1> GetAsync(
        GetGiftsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<GiftV1>(GetAsyncCore(request, options, cancellationToken));
    }

    /// <summary>
    /// Changes a gift's or pledge's amount, gift date, payment type, fund, campaign, subject and description,
    /// with the same rules the gift's edit window applies. Send only the fields to change: a field left out
    /// keeps its value. Send an empty string to clear `fund_id`, `campaign_id` or
    /// `description`; the other fields cannot be cleared.
    ///
    ///
    /// The donor, the record type (`type`), soft credits, `is_completed`,
    /// `assigned_to_user_id`, `gift_acknowledgement_sent` and any field not listed in the request
    /// body cannot be changed here. A request that sends one, or a value that is refused, returns
    /// `400 validation_failed`, and nothing in the request is saved. Each refused field is named in
    /// `details`, and in `param` when only one field is refused; a refusal from the gift's own save rules
    /// (for example a zero amount, or a closed fund) names no field.
    /// On a gift given online, the amount, gift date and payment type cannot be changed; its other fields can.
    /// A pledge has no payment type, and `Online` cannot be chosen as a payment type.
    ///
    ///
    /// Returns the gift or pledge as `GET /api/v1/gifts/{id}` returns it after the change. Returns
    /// `404 gift_not_found`, naming `id` in `param`, when no gift or pledge with that ID belongs
    /// to this institution. Send `dry_run` to check the change and see the result without saving it,
    /// and an `Idempotency-Key` header so a retry returns the first answer.
    /// </summary>
    /// <example><code>
    /// await client.Gifts.UpdateAsync(new UpdateGiftV1Request { Id = "id" });
    /// </code></example>
    public WithRawResponseTask<GiftV1> UpdateAsync(
        UpdateGiftV1Request request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<GiftV1>(
            UpdateAsyncCore(request, options, cancellationToken)
        );
    }
}
