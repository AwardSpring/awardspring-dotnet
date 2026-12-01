using AwardSpring.Net.Core;
using global::System.Text.Json;

namespace AwardSpring.Net;

public partial class DonorsClient : IDonorsClient
{
    private readonly RawClient _client;

    internal DonorsClient(RawClient client)
    {
        _client = client;
    }

    /// <summary>
    /// Returns one page at a time. With no `sort` and no `q`, donors are listed by
    /// `id`, lowest first.
    ///
    ///
    /// Sort with `sort`. `name` lists donors A to Z, ignoring case: an organization by its
    /// organization name, and a person by last name, then first name. A person with no last name
    /// is listed by first name, and a donor with no name at all comes last. `last_contacted`
    /// lists the most recently contacted donors first, by `last_contacted_at`; donors who
    /// have never been contacted come last. `longest_since_contact` is the other way round: donors
    /// never contacted first, then the oldest contact. Donors who tie are listed by `id`: lowest
    /// first for `name` and `longest_since_contact`, highest first for `last_contacted`.
    ///
    ///
    /// Narrow the list with `level` to donors at one or more levels, for example
    /// `level=major,principal`. A donor's level comes from their giving, so a request made as
    /// a signed-in user who may not see donors' giving returns `403 permission_denied` when
    /// it filters by level. Sorting is open to everyone who can list donors.
    ///
    ///
    /// Narrow the list with `giving_status` to donors with one or more giving statuses, for
    /// example `giving_status=recurring,new`. `Recurring`: the donor has a recurring gift
    /// that is still running (not cancelled or stopped, and not past its end date) and at least one
    /// payment from it has gone through. `New`: the donor's first gift was in the last 12
    /// months. `Lapsed`: the donor's last gift was more than 12 months ago. The 12 months count
    /// back from now, not from the start of a fiscal year. A donor who fits more than one takes the
    /// first of `Recurring`, `New`, `Lapsed`. A donor who has never given has no giving
    /// status, and neither does one whose first gift was more than 12 months ago and who has given
    /// again within the last 12 months. With `level` as well, a donor must match both. A
    /// request made as a signed-in user who may not see donors' giving returns
    /// `403 permission_denied` when it filters by giving status.
    ///
    ///
    /// Search with `q` (at least `2` characters). Every word you type must match the
    /// start of a word in the donor's first name, last name or organization, or the start of
    /// their email address, so `jane smi` finds Jane Smith. Matches inside a word are not
    /// found: `co` finds `Coworking` but not `Waco`. Where digits and letters
    /// touch, a word is also split there, so `25co` finds `25N Coworking`.
    ///
    ///
    /// Without `sort`, search results come in three groups: first, donors whose full name or
    /// organization starts with the search (for a search with no spaces, compared with the spaces
    /// taken out, so `janesmith` finds Jane Smith); next, donors where every word starts a
    /// word in their name or organization; last, donors matched only through their email address.
    /// Within a group, donors are listed by `id`, lowest first, so the order holds from one
    /// page to the next. With `sort`, the search only decides which donors are listed and
    /// the sort decides their order.
    ///
    ///
    /// To find a donor by the ID your own files give them, send `external_id`. Only a donor whose
    /// `external_id` is exactly that value is listed, ignoring case and spaces around it, so `90006`
    /// does not find `900060`. A donor with no email is found the same way. More than one donor can share
    /// an External ID, so read every row.
    ///
    /// `sort`, `level`, `giving_status`, `q` and `external_id` work together. Send the
    /// same ones on every page: a cursor sent with a different `sort`, `level`, `giving_status`,
    /// `q` or `external_id` returns `400 invalid_cursor`. A search shorter than `2` characters, or an
    /// unknown `level`, `giving_status` or `sort`, returns `400 validation_failed`
    /// with `param` set to the parameter at fault.
    ///
    ///
    /// Send `include_custom_fields=true` to get each donor's answers to the school's donor custom fields in
    /// `custom_fields` on every row: the same fields and answers the donor's profile shows, with no value for a
    /// field the donor has not answered. Each field carries `name`, `kind`, `value` and
    /// `selected`; a field's `choices` are left off list rows and come with the donor's profile. Without it,
    /// rows carry no `custom_fields`. To list only donors with
    /// a given answer, send `custom_field` (the field's name, not case sensitive) and `custom_field_value`
    /// together: a text field matches ignoring case, a number field by its value (trailing zeros ignored), and a select field when the donor
    /// chose the option with that name. Date fields cannot be filtered. A name that no donor custom field has, or
    /// that more than one has, one of the two sent without the other, or a date field, returns
    /// `400 validation_failed` with `param` set to the parameter at fault. Both work with `q`,
    /// `sort`, `level` and `giving_status`; send the same ones on every page, and send
    /// `include_custom_fields` on every page to keep the answers on later pages.
    ///
    ///
    /// To keep a copy in sync, send `changed_since`, a time in UTC epoch seconds. The list then holds
    /// only the donors whose stored details changed at or after that time, in the order they changed,
    /// oldest change first, by `last_changed_at`. A new gift does not count as a change to its donor.
    /// Archiving or restoring a donor counts as a change: an archived donor stays in the list with
    /// `archived: true`, including one who is a donor only through an extra Donor role, and comes back
    /// with `archived: false` once restored. A donor removed since that time is listed too, at the time it was removed, with only
    /// `object`, `id`, `deleted: true` and `removed_at`. That includes a person who stops
    /// being a donor but keeps their account, for example when their Donor role is removed; their gifts are
    /// not removed with it. If that person becomes a donor again, the same `id` is listed again as a
    /// change, after its removal. A removed donor keeps no
    /// giving or custom field answers, so a list narrowed by `level`, `giving_status` or
    /// `custom_field` leaves removals out: keep one `changed_since` sync with no other filter to
    /// learn of them. Every page carries `complete_up_to`, the same on
    /// every page of one walk; start the next sync from it. A donor may appear in two syncs in a row, but
    /// none is missed.
    ///
    /// `changed_since` works with `level`, `giving_status` and `custom_field`. With `sort`, `q` or
    /// `external_id` it returns `400 validation_failed` with `param` naming the parameter it cannot
    /// be combined with. A time in the future, or anything but a whole number of seconds, returns
    /// `400 validation_failed` with `param` set to `changed_since`. A cursor sent with a
    /// different `changed_since` returns `400 invalid_cursor`.
    ///
    ///
    /// Assistant capability: `springiq_list_donors`. Required permission: Donors (applies when called on behalf of a signed-in person).
    /// </summary>
    private WithRawResponseTask<DonorListItemV1ListResponse> ListInternalAsync(
        ListDonorsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<DonorListItemV1ListResponse>(
            ListInternalAsyncCore(request, options, cancellationToken)
        );
    }

    private async Task<WithRawResponse<DonorListItemV1ListResponse>> ListInternalAsyncCore(
        ListDonorsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new AwardSpring.Net.Core.QueryStringBuilder.Builder(capacity: 13)
            .Add("q", request.Q)
            .Add("external_id", request.ExternalId)
            .Add("level", request.Level)
            .Add("giving_status", request.GivingStatus)
            .Add("sort", request.Sort)
            .Add("include_custom_fields", request.IncludeCustomFields)
            .Add("custom_field", request.CustomField)
            .Add("custom_field_value", request.CustomFieldValue)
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
                    Path = "api/v1/donors",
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
                var responseData = JsonUtils.Deserialize<DonorListItemV1ListResponse>(
                    responseBody
                )!;
                return new WithRawResponse<DonorListItemV1ListResponse>()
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

    private async Task<WithRawResponse<DonorV1>> CreateAsyncCore(
        CreateDonorV1Request request,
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
                    Path = "api/v1/donors",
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
                var responseData = JsonUtils.Deserialize<DonorV1>(responseBody)!;
                return new WithRawResponse<DonorV1>()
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

    private async Task<WithRawResponse<DonorDetailV1>> GetAsyncCore(
        GetDonorsRequest request,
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
                        "api/v1/donors/{0}",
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
                var responseData = JsonUtils.Deserialize<DonorDetailV1>(responseBody)!;
                return new WithRawResponse<DonorDetailV1>()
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

    private async Task<WithRawResponse<DonorV1>> UpdateAsyncCore(
        UpdateDonorV1Request request,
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
                    Method = HttpMethod.Put,
                    Path = string.Format(
                        "api/v1/donors/{0}",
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
                var responseData = JsonUtils.Deserialize<DonorV1>(responseBody)!;
                return new WithRawResponse<DonorV1>()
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

    private async Task<WithRawResponse<DonorNotesV1>> UpdateNotesAsyncCore(
        UpdateDonorNotesV1Request request,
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
                    Method = HttpMethod.Put,
                    Path = string.Format(
                        "api/v1/donors/{0}/notes",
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
                var responseData = JsonUtils.Deserialize<DonorNotesV1>(responseBody)!;
                return new WithRawResponse<DonorNotesV1>()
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
    /// Returns one page at a time. With no `sort` and no `q`, donors are listed by
    /// `id`, lowest first.
    ///
    ///
    /// Sort with `sort`. `name` lists donors A to Z, ignoring case: an organization by its
    /// organization name, and a person by last name, then first name. A person with no last name
    /// is listed by first name, and a donor with no name at all comes last. `last_contacted`
    /// lists the most recently contacted donors first, by `last_contacted_at`; donors who
    /// have never been contacted come last. `longest_since_contact` is the other way round: donors
    /// never contacted first, then the oldest contact. Donors who tie are listed by `id`: lowest
    /// first for `name` and `longest_since_contact`, highest first for `last_contacted`.
    ///
    ///
    /// Narrow the list with `level` to donors at one or more levels, for example
    /// `level=major,principal`. A donor's level comes from their giving, so a request made as
    /// a signed-in user who may not see donors' giving returns `403 permission_denied` when
    /// it filters by level. Sorting is open to everyone who can list donors.
    ///
    ///
    /// Narrow the list with `giving_status` to donors with one or more giving statuses, for
    /// example `giving_status=recurring,new`. `Recurring`: the donor has a recurring gift
    /// that is still running (not cancelled or stopped, and not past its end date) and at least one
    /// payment from it has gone through. `New`: the donor's first gift was in the last 12
    /// months. `Lapsed`: the donor's last gift was more than 12 months ago. The 12 months count
    /// back from now, not from the start of a fiscal year. A donor who fits more than one takes the
    /// first of `Recurring`, `New`, `Lapsed`. A donor who has never given has no giving
    /// status, and neither does one whose first gift was more than 12 months ago and who has given
    /// again within the last 12 months. With `level` as well, a donor must match both. A
    /// request made as a signed-in user who may not see donors' giving returns
    /// `403 permission_denied` when it filters by giving status.
    ///
    ///
    /// Search with `q` (at least `2` characters). Every word you type must match the
    /// start of a word in the donor's first name, last name or organization, or the start of
    /// their email address, so `jane smi` finds Jane Smith. Matches inside a word are not
    /// found: `co` finds `Coworking` but not `Waco`. Where digits and letters
    /// touch, a word is also split there, so `25co` finds `25N Coworking`.
    ///
    ///
    /// Without `sort`, search results come in three groups: first, donors whose full name or
    /// organization starts with the search (for a search with no spaces, compared with the spaces
    /// taken out, so `janesmith` finds Jane Smith); next, donors where every word starts a
    /// word in their name or organization; last, donors matched only through their email address.
    /// Within a group, donors are listed by `id`, lowest first, so the order holds from one
    /// page to the next. With `sort`, the search only decides which donors are listed and
    /// the sort decides their order.
    ///
    ///
    /// To find a donor by the ID your own files give them, send `external_id`. Only a donor whose
    /// `external_id` is exactly that value is listed, ignoring case and spaces around it, so `90006`
    /// does not find `900060`. A donor with no email is found the same way. More than one donor can share
    /// an External ID, so read every row.
    ///
    /// `sort`, `level`, `giving_status`, `q` and `external_id` work together. Send the
    /// same ones on every page: a cursor sent with a different `sort`, `level`, `giving_status`,
    /// `q` or `external_id` returns `400 invalid_cursor`. A search shorter than `2` characters, or an
    /// unknown `level`, `giving_status` or `sort`, returns `400 validation_failed`
    /// with `param` set to the parameter at fault.
    ///
    ///
    /// Send `include_custom_fields=true` to get each donor's answers to the school's donor custom fields in
    /// `custom_fields` on every row: the same fields and answers the donor's profile shows, with no value for a
    /// field the donor has not answered. Each field carries `name`, `kind`, `value` and
    /// `selected`; a field's `choices` are left off list rows and come with the donor's profile. Without it,
    /// rows carry no `custom_fields`. To list only donors with
    /// a given answer, send `custom_field` (the field's name, not case sensitive) and `custom_field_value`
    /// together: a text field matches ignoring case, a number field by its value (trailing zeros ignored), and a select field when the donor
    /// chose the option with that name. Date fields cannot be filtered. A name that no donor custom field has, or
    /// that more than one has, one of the two sent without the other, or a date field, returns
    /// `400 validation_failed` with `param` set to the parameter at fault. Both work with `q`,
    /// `sort`, `level` and `giving_status`; send the same ones on every page, and send
    /// `include_custom_fields` on every page to keep the answers on later pages.
    ///
    ///
    /// To keep a copy in sync, send `changed_since`, a time in UTC epoch seconds. The list then holds
    /// only the donors whose stored details changed at or after that time, in the order they changed,
    /// oldest change first, by `last_changed_at`. A new gift does not count as a change to its donor.
    /// Archiving or restoring a donor counts as a change: an archived donor stays in the list with
    /// `archived: true`, including one who is a donor only through an extra Donor role, and comes back
    /// with `archived: false` once restored. A donor removed since that time is listed too, at the time it was removed, with only
    /// `object`, `id`, `deleted: true` and `removed_at`. That includes a person who stops
    /// being a donor but keeps their account, for example when their Donor role is removed; their gifts are
    /// not removed with it. If that person becomes a donor again, the same `id` is listed again as a
    /// change, after its removal. A removed donor keeps no
    /// giving or custom field answers, so a list narrowed by `level`, `giving_status` or
    /// `custom_field` leaves removals out: keep one `changed_since` sync with no other filter to
    /// learn of them. Every page carries `complete_up_to`, the same on
    /// every page of one walk; start the next sync from it. A donor may appear in two syncs in a row, but
    /// none is missed.
    ///
    /// `changed_since` works with `level`, `giving_status` and `custom_field`. With `sort`, `q` or
    /// `external_id` it returns `400 validation_failed` with `param` naming the parameter it cannot
    /// be combined with. A time in the future, or anything but a whole number of seconds, returns
    /// `400 validation_failed` with `param` set to `changed_since`. A cursor sent with a
    /// different `changed_since` returns `400 invalid_cursor`.
    ///
    ///
    /// Assistant capability: `springiq_list_donors`. Required permission: Donors (applies when called on behalf of a signed-in person).
    /// </summary>
    /// <example><code>
    /// await client.Donors.ListAsync(new ListDonorsRequest());
    /// </code></example>
    public async Task<Pager<DonorListItemV1>> ListAsync(
        ListDonorsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        if (request is not null)
        {
            request = request with { };
        }
        var pager = await CursorPager<
            ListDonorsRequest,
            RequestOptions?,
            DonorListItemV1ListResponse,
            string?,
            DonorListItemV1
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
    /// Creates either an individual or an organization, depending on `role`. Send
    /// `dry_run` to validate the request without saving it, and an `Idempotency-Key`
    /// header so a retry cannot create the same donor twice.
    ///
    /// Assistant capability: `springiq_create_donor`. Required permission: Donors (applies when called on behalf of a signed-in person).
    /// </summary>
    /// <example><code>
    /// await client.Donors.CreateAsync(new CreateDonorV1Request());
    /// </code></example>
    public WithRawResponseTask<DonorV1> CreateAsync(
        CreateDonorV1Request request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<DonorV1>(
            CreateAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Includes giving totals for the donor's lifetime and the current year, their most recent
    /// gift, their notes, the tags on the donor, and their answers to the institution's donor custom
    /// fields. `id` is the donor's stored ID. Returns `404 donor_not_found`
    /// naming `id` if no such donor belongs to this institution.
    ///
    /// Assistant capability: `springiq_get_donor_profile`. Required permission: Donors (applies when called on behalf of a signed-in person).
    /// </summary>
    /// <example><code>
    /// await client.Donors.GetAsync(new GetDonorsRequest { Id = "id" });
    /// </code></example>
    public WithRawResponseTask<DonorDetailV1> GetAsync(
        GetDonorsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<DonorDetailV1>(
            GetAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Only the fields present in the request body change; anything omitted is left alone. Send
    /// `dry_run` to validate the request without saving it. `id` takes any donor
    /// `GET /api/v1/donors/{id}` returns, an archived one included; the donor stays archived.
    ///
    /// <b>Administrator accounts:</b> a program with an API key never changes an account that holds an
    /// administrator role. A donor who is also an administrator returns `400 validation_failed` naming
    /// `id`, and nothing is saved; change them in AwardSpring instead.
    /// </summary>
    /// <example><code>
    /// await client.Donors.UpdateAsync(new UpdateDonorV1Request { Id = "id" });
    /// </code></example>
    public WithRawResponseTask<DonorV1> UpdateAsync(
        UpdateDonorV1Request request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<DonorV1>(
            UpdateAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Replaces the donor's free-text notes. `id` is the donor's stored ID, and takes any donor
    /// `GET /api/v1/donors/{id}` returns, an archived one included. Returns
    /// `404 donor_not_found` naming `id` if no such donor belongs to this institution.
    ///
    /// <b>Administrator accounts:</b> a program with an API key never changes an account that holds an
    /// administrator role. A donor who is also an administrator returns `400 validation_failed` naming
    /// `id`, and the notes are not saved; change them in AwardSpring instead.
    /// </summary>
    /// <example><code>
    /// await client.Donors.UpdateNotesAsync(new UpdateDonorNotesV1Request { Id = "id" });
    /// </code></example>
    public WithRawResponseTask<DonorNotesV1> UpdateNotesAsync(
        UpdateDonorNotesV1Request request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<DonorNotesV1>(
            UpdateNotesAsyncCore(request, options, cancellationToken)
        );
    }
}
