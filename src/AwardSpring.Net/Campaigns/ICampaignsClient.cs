using AwardSpring.Net.Core;

namespace AwardSpring.Net;

public partial interface ICampaignsClient
{
    /// <summary>
    /// Returns the campaigns belonging to the institution your API key is issued for, archived ones included
    /// (`is_active` is false), in the standard list envelope (`object: "list"`, `has_more`,
    /// `next_cursor`, `previous_cursor`, `data`). Page forward by passing the returned
    /// `next_cursor` as `starting_after`. Filter with `?q=` (case-insensitive substring match on
    /// the campaign name).
    ///
    /// Assistant capability: `springiq_list_campaigns`. Required permission: Donors (applies when called on behalf of a signed-in person).
    /// </summary>
    Task<Pager<CampaignListItemV1>> ListAsync(
        ListCampaignsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
