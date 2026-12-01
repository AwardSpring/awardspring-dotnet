using AwardSpring.Net.Core;

namespace AwardSpring.Net;

public partial interface IGiftImportsClient
{
    /// <summary>
    /// Returns one page at a time, the most recent import first. Each import has its `id`, when it was run
    /// (`created_at`, UTC epoch seconds), who ran it (`ran_by_name`), how many gifts it created
    /// (`gifts_created`) and how many of those already count as acknowledged
    /// (`gifts_acknowledged`): the gift, or another line of the same payment, has an acknowledgement sent or recorded. Pledges the import created are not counted, and a gift that was deleted is not.
    ///
    ///
    /// Only imports run after gifts began recording the import that created them are listed: the gifts an older
    /// import created carry no link to it, so that import does not appear. An import that is still running is not
    /// listed until it finishes.
    ///
    ///
    /// Assistant capability: `springiq_list_gift_imports`. Required permission: Donors (applies when called on behalf of a signed-in person).
    /// </summary>
    Task<Pager<GiftImportV1>> ListAsync(
        ListGiftImportsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
