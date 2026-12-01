using AwardSpring.Net.Core;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[Serializable]
public record ListProgressReviewerAssignmentsRequest
{
    /// <summary>
    /// Optional: one review group by its stored ID (`?review_group_id=`).
    /// </summary>
    [JsonIgnore]
    public string? ReviewGroupId { get; set; }

    /// <summary>
    /// Optional, instead of `review_group_id`: one review group by name (`?review_group_name=`), matched
    /// whole and ignoring case, or else as part of a name.
    /// </summary>
    [JsonIgnore]
    public string? ReviewGroupName { get; set; }

    /// <summary>
    /// Optional (`?award_cycle_id=`): the award cycle whose groups to list, or with `review_group_name`
    /// the cycle to look for the name in. Leave it out to list the current award cycle's groups.
    /// </summary>
    [JsonIgnore]
    public string? AwardCycleId { get; set; }

    /// <summary>
    /// Optional (`?behind_only=true`): list only reviewers who have finished fewer reviews than they were given.
    /// </summary>
    [JsonIgnore]
    public bool? BehindOnly { get; set; }

    /// <summary>
    /// Page size. Defaults to 25. Values outside 1–100 are clamped rather than rejected.
    /// </summary>
    [JsonIgnore]
    public int? Limit { get; set; }

    /// <summary>
    /// Opaque cursor. Pass the `next_cursor` from the previous page to page forward. Send it or `ending_before`, never both: a request with both returns `400 validation_failed`.
    /// </summary>
    [JsonIgnore]
    public string? StartingAfter { get; set; }

    /// <summary>
    /// Opaque cursor. Pass the `previous_cursor` from the current page to page backward. Send it or `starting_after`, never both: a request with both returns `400 validation_failed`.
    /// </summary>
    [JsonIgnore]
    public string? EndingBefore { get; set; }

    /// <summary>
    /// Optional extras to add to the response, comma-separated. `total_count` is the only supported value: it adds `total_count`, the number of records that match this request across all pages. The count is taken fresh at the moment of each request, so it can change while you page; ask for it on the first page. Without it, `total_count` is left out of the response. Asking or not never invalidates a cursor. Any other value returns `400 validation_failed`.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<ListProgressReviewerAssignmentsRequestIncludeItem> Include { get; set; } =
        new List<ListProgressReviewerAssignmentsRequestIncludeItem>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
