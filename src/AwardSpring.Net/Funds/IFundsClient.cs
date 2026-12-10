using AwardSpring.Net.Core;

namespace AwardSpring.Net;

public partial interface IFundsClient
{
    /// <summary>
    /// Returns the funds belonging to the institution your API key is issued for, in the standard list envelope
    /// (`object: "list"`, `has_more`, `next_cursor`, `previous_cursor`,
    /// `data`). Page forward by passing the returned `next_cursor` as
    /// `starting_after`. Filter with `?q=` (case-insensitive substring match on the
    /// fund name).
    ///
    /// Each fund carries `id` (its stored ID) and `name`. The `fund_id` field is
    /// deprecated: it holds the same value as `name` and will be removed 90 days after the
    /// release that introduced `name`. Read `name` instead.
    ///
    /// Assistant capability: `springiq_list_funds`. Required permission: Funds (applies when called on behalf of a signed-in person).
    /// </summary>
    Task<Pager<FundListItemV1>> ListAsync(
        ListFundsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
